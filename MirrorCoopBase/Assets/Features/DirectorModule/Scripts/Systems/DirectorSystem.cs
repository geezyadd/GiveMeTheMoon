using System.Collections.Generic;
using Features.DirectorModule.Contracts;
using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DirectorModule.Scripts.Systems {
    // Server, every frame while the ship cruises: samples the sensors, lets the tension fall, steps the phases, gives a
    // phase its share of the run's budget and spends it on threat cards at the phase's pace, never above the phase's
    // and the contract's ceiling; a peak picks cards at the contract's floor first. A relief may bring one positive
    // card (its chance rolled when the relief begins), tried on every sample, apart from the budget and the tension.
    // One card at a time (CardOverlapRule): nothing new starts while a threat runs or a positive card stands.
    public sealed class DirectorSystem : ITickable {
        private const string LOG_PREFIX = "[Director] ";

        private readonly DirectorConfiguration _directorConfiguration;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly DirectorSampler _directorSampler;
        private readonly DirectorSignals _directorSignals;
        private readonly TensionModel _tensionModel;
        private readonly TensionPacing _tensionPacing;
        private readonly TensionDecay _tensionDecay;
        private readonly ThreatBudgetRule _threatBudgetRule;
        private readonly ThreatSelector _threatSelector;
        private readonly ThreatRegistry _threatRegistry;
        private readonly PositiveCardPacing _positiveCardPacing;
        private readonly List<IThreatRun> _threatRuns = new();
        private readonly List<IThreatRun> _positiveRuns = new();
        private bool _isCruising;
        private float _sampleLeft;
        private float _startLeft;
        private float _phaseBudget;
        private DirectorHold _activeHold;

        public bool IsDirecting => _isCruising;
        public float PhaseBudgetLeft => _phaseBudget;
        public string ActiveHoldName => _activeHold?.DisplayName;

        public DirectorSystem(
            DirectorConfiguration directorConfiguration,
            IReadOnlyShipRunModel shipRunModel,
            DirectorSampler directorSampler,
            DirectorSignals directorSignals,
            TensionModel tensionModel,
            TensionPacing tensionPacing,
            TensionDecay tensionDecay,
            ThreatBudgetRule threatBudgetRule,
            ThreatSelector threatSelector,
            ThreatRegistry threatRegistry,
            PositiveCardPacing positiveCardPacing) {
            _directorConfiguration = directorConfiguration;
            _shipRunModel = shipRunModel;
            _directorSampler = directorSampler;
            _directorSignals = directorSignals;
            _tensionModel = tensionModel;
            _tensionPacing = tensionPacing;
            _tensionDecay = tensionDecay;
            _threatBudgetRule = threatBudgetRule;
            _threatSelector = threatSelector;
            _threatRegistry = threatRegistry;
            _positiveCardPacing = positiveCardPacing;
        }

        public void Tick() {
            if (CanDirect() == false) {
                if (_isCruising)
                    EndCruise();

                return;
            }

            if (_isCruising == false)
                BeginCruise();

            float deltaTime = Time.deltaTime;
            _tensionDecay.Tick(deltaTime);
            bool isSampled = SampleWhenDue(deltaTime);
            if (UpdateHold())
                return;

            if (_tensionPacing.Tick(deltaTime))
                BeginPhase();

            _threatRuns.RemoveAll(run => run.IsFinished);
            _positiveRuns.RemoveAll(run => run.IsFinished);
            if (_activeHold != null)
                return;

            StartThreatsWhenDue(deltaTime);
            if (isSampled)
                StartPositiveWhenDue();
        }

        // Debug: start the phase now (its budget is worked out again).
        public void ForcePhase(TensionPhase phase) {
            if (_isCruising == false)
                return;

            _tensionPacing.Force(phase);
            BeginPhase();
        }

        // Debug: start one card now, whatever the budget, the phase and the limits (its own checks still apply).
        public bool ForceThreat(ThreatDefinition threat) {
            _directorSampler.Sample();
            return TryStart(threat, true);
        }

        private bool CanDirect() =>
            NetworkServer.active
            && _directorConfiguration.IsEnabled
            && _shipRunModel.IsAvailable
            && _shipRunModel.Phase == ShipRunPhase.Cruise;

        // A relief hold sends the director to relief and keeps it there (true: skip the rest of the tick); a pause hold
        // only stops new threats while the phase runs on.
        private bool UpdateHold() {
            bool isHeld = DirectorHoldRule.TryFindActive(_directorConfiguration.Holds, _directorSignals, out DirectorHold hold);
            if (isHeld && hold != _activeHold) {
                Debug.Log($"{LOG_PREFIX}hold: {hold.DisplayName} - {(hold.IsRelief ? "relief" : "pause")}, no new threats");
                if (hold.IsRelief && _tensionModel.Phase != TensionPhase.Relief)
                    _tensionPacing.Force(TensionPhase.Relief);

                if (hold.IsRelief) {
                    _phaseBudget = 0f;
                    CancelThreats();
                }
            }
            else if (isHeld == false && _activeHold != null)
                Debug.Log($"{LOG_PREFIX}hold over: {_activeHold.DisplayName}");

            _activeHold = isHeld ? hold : null;
            return isHeld && hold.IsRelief;
        }

        // A relief hold (the crew at a point of interest) calls off the threats still running; positive cards stay.
        private void CancelThreats() {
            foreach (IThreatRun run in _threatRuns) {
                if (run.IsFinished == false)
                    run.Cancel();
            }

            if (_threatRuns.Count > 0)
                Debug.Log($"{LOG_PREFIX}hold cancelled {_threatRuns.Count} running threat(s)");
            _threatRuns.Clear();
        }

        private void BeginCruise() {
            _isCruising = true;
            _activeHold = null;
            _threatRuns.Clear();
            _positiveRuns.Clear();
            _threatSelector.Reset();
            _tensionPacing.Reset();
            _tensionDecay.Reset();
            _directorSampler.Sample();
            UpdateRestScale();
            _sampleLeft = _directorConfiguration.SampleIntervalSeconds;
            BeginPhase();
        }

        // Threats already started run on by their own rules; the tension starts from zero next cruise.
        private void EndCruise() {
            _isCruising = false;
            _activeHold = null;
            _phaseBudget = 0f;
            _tensionModel.Reset();
            Debug.Log($"{LOG_PREFIX}cruise over");
        }

        private bool SampleWhenDue(float deltaTime) {
            _sampleLeft -= deltaTime;
            if (_sampleLeft > 0f)
                return false;

            _sampleLeft = _directorConfiguration.SampleIntervalSeconds;
            _directorSampler.Sample();
            UpdateRestScale();
            return true;
        }

        private void UpdateRestScale() {
            float living = _directorSignals.Read(DirectorSignalIds.LIVING_PLAYERS, 1f);
            _tensionPacing.RestScale = _directorConfiguration.RestSecondsByLivingPlayers.Evaluate(Mathf.Max(living, 1f));
        }

        private void BeginPhase() {
            DirectorPhaseSettings settings = _directorConfiguration.GetPhase(_tensionModel.Phase);
            float budget = _threatBudgetRule.Calculate(_shipRunModel.LoopIndex, _directorSignals);
            _phaseBudget = settings.MaxCardTension > 0f ? Mathf.Max(budget * settings.BudgetShare, settings.MinBudget) : 0f;
            _startLeft = settings.StartIntervalSeconds * 0.5f;
            _positiveCardPacing.BeginPhase(_tensionModel.Phase, Random.value);
            Debug.Log($"{LOG_PREFIX}{_tensionModel.Phase}, tension {_tensionModel.Tension:0.00}, budget {_phaseBudget:0.00} of {budget:0.00}, " +
                      $"cards up to {MaxCardTension(settings):0.00} (contract floor {_tensionModel.Floor:0.00}, ceiling {_tensionModel.Ceiling:0.00}) " +
                      $"(loop {_shipRunModel.LoopIndex}, living {_directorSignals.Read(DirectorSignalIds.LIVING_PLAYERS):0}, rest x{_tensionPacing.RestScale:0.00}, " +
                      $"hull {_directorSignals.Read(DirectorSignalIds.HULL_SHARE):0.00}, difficulty {_threatBudgetRule.Difficulty:0.00})");
        }

        private void StartThreatsWhenDue(float deltaTime) {
            DirectorPhaseSettings settings = _directorConfiguration.GetPhase(_tensionModel.Phase);
            if (settings.MaxCardTension <= 0f || _phaseBudget <= 0f || IsWholeCrewOverboard()
                || CardOverlapRule.CanStartThreat(_threatRuns.Count, _positiveRuns.Count) == false)
                return;

            _startLeft -= deltaTime;
            if (_startLeft > 0f)
                return;

            _startLeft = settings.StartIntervalSeconds;
            float floor = _tensionModel.Phase == TensionPhase.Peak ? _tensionModel.Floor : 0f;
            if (_threatSelector.TryPick(_phaseBudget, MaxCardTension(settings), floor, _shipRunModel.LoopIndex, Time.time, out ThreatDefinition threat)
                && TryStart(threat))
                _phaseBudget -= threat.Tension;
        }

        private void StartPositiveWhenDue() {
            if (_positiveCardPacing.IsDue == false || IsWholeCrewOverboard()
                || CardOverlapRule.CanStartPositive(_threatRuns.Count, _positiveRuns.Count) == false)
                return;

            if (_threatSelector.TryPickPositive(_shipRunModel.LoopIndex, Time.time, out ThreatDefinition card) && TryStart(card))
                _positiveCardPacing.MarkStarted();
        }

        private float MaxCardTension(DirectorPhaseSettings settings) =>
            Mathf.Min(settings.MaxCardTension, _tensionModel.Ceiling);

        // Fairness: no new threat while nobody is on board to answer it (the ship stands and waits for them).
        private bool IsWholeCrewOverboard() {
            float living = _directorSignals.Read(DirectorSignalIds.LIVING_PLAYERS);
            return living > 0f && _directorSignals.Read(DirectorSignalIds.OVERBOARD_PLAYERS) >= living;
        }

        private bool TryStart(ThreatDefinition threat, bool isForced = false) {
            if (_threatRegistry.TryGet(threat.Id, out IThreatHandler handler) == false)
                return false;

            ThreatContext context = new(threat.Id, threat.Amount, _shipRunModel.LoopIndex, _directorSignals, isForced);
            if (handler.CanStart(context) == false)
                return false;

            IThreatRun run = handler.Start(context);
            bool isStarted = run.Outcome != ThreatOutcome.Failed;
            if (isStarted) {
                _threatSelector.MarkStarted(threat, Time.time);
                (threat.IsPositive ? _positiveRuns : _threatRuns).Add(run);
                AddStartTension(threat);
            }

            Debug.Log($"{LOG_PREFIX}{threat.DisplayName} (tension {threat.Tension:0.00}, amount {threat.Amount}): {(isStarted ? "started" : "failed")}, " +
                      $"run tension {_tensionModel.Tension:0.00}, budget left {_phaseBudget:0.00}");
            return isStarted;
        }

        private void AddStartTension(ThreatDefinition card) {
            if (card.IsPositive == false)
                _tensionModel.Add(card.Tension * _directorConfiguration.TensionOnCardStart);
        }
    }
}
