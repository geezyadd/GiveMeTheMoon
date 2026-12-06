using System.Collections.Generic;
using Features.DirectorModule.Contracts;
using Features.DirectorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Core {
    // From every card: registered handler -> tension within the limit and the budget left -> loop -> cooldown -> not the
    // last one again -> conditions -> the handler's own check; then, when a floor is given and some cards reach it, only
    // those; then a pick by weight (the card's weight scaled by its weight modifiers at the last sample). Positive cards are picked apart from the threats (TryPickPositive): no budget, no
    // tension limit, no floor; loop, cooldown, conditions and the handler's check as for a threat.
    public sealed class ThreatSelector {
        private const float EPSILON = 0.0001f;

        private readonly DirectorConfiguration _directorConfiguration;
        private readonly ThreatRegistry _threatRegistry;
        private readonly DirectorSignals _directorSignals;
        private readonly Dictionary<string, float> _readyAt = new();
        private readonly List<ThreatDefinition> _candidates = new();
        private readonly List<float> _candidateWeights = new();
        private string _lastId;

        public ThreatSelector(DirectorConfiguration directorConfiguration, ThreatRegistry threatRegistry, DirectorSignals directorSignals) {
            _directorConfiguration = directorConfiguration;
            _threatRegistry = threatRegistry;
            _directorSignals = directorSignals;
        }

        public bool TryPick(float budgetLeft, float maxTension, float floor, int loopIndex, float now, out ThreatDefinition threat) {
            _candidates.Clear();
            IReadOnlyList<ThreatDefinition> threats = _directorConfiguration.Threats;
            for (int i = 0; i < threats.Count; i++) {
                if (CanPick(threats[i], budgetLeft, maxTension, loopIndex, now))
                    _candidates.Add(threats[i]);
            }

            KeepFloor(floor);
            threat = PickByWeight();
            return threat != null;
        }

        public bool TryPickPositive(int loopIndex, float now, out ThreatDefinition card) {
            _candidates.Clear();
            IReadOnlyList<ThreatDefinition> cards = _directorConfiguration.Threats;
            for (int i = 0; i < cards.Count; i++) {
                if (CanPickPositive(cards[i], loopIndex, now))
                    _candidates.Add(cards[i]);
            }

            card = PickByWeight();
            return card != null;
        }

        // A positive card does not count as the last threat: the threats' no-repeat rule is about threats only.
        public void MarkStarted(ThreatDefinition threat, float now) {
            _readyAt[threat.Id] = now + threat.CooldownSeconds;
            if (threat.IsPositive == false)
                _lastId = threat.Id;
        }

        public void Reset() {
            _readyAt.Clear();
            _lastId = null;
        }

        public string ReadBlockReason(ThreatDefinition threat, int loopIndex, float now) {
            if (_threatRegistry.TryGet(threat.Id, out IThreatHandler handler) == false)
                return "no handler registered";
            if (loopIndex < threat.MinLoop)
                return $"from loop {threat.MinLoop}";
            if (_readyAt.TryGetValue(threat.Id, out float readyAt) && now < readyAt)
                return $"cooldown {readyAt - now:0}s";
            if (DirectorConditionRule.AreAllMet(threat.Conditions, _directorSignals) == false)
                return "conditions not met";
            return handler.CanStart(new ThreatContext(threat.Id, threat.Amount, loopIndex, _directorSignals)) ? null : "handler says no";
        }

        private bool CanPick(ThreatDefinition threat, float budgetLeft, float maxTension, int loopIndex, float now) =>
            threat.IsPositive == false
            && ThreatWeightRule.Calculate(threat, _directorSignals) > 0f
            && threat.Tension <= maxTension + EPSILON
            && threat.Tension <= budgetLeft + EPSILON
            && threat.Id != _lastId
            && ReadBlockReason(threat, loopIndex, now) == null;

        private bool CanPickPositive(ThreatDefinition card, int loopIndex, float now) =>
            card.IsPositive && ThreatWeightRule.Calculate(card, _directorSignals) > 0f && ReadBlockReason(card, loopIndex, now) == null;

        // The peak's floor: heavy enough cards first; lighter ones only when none of them can come.
        private void KeepFloor(float floor) {
            if (floor <= 0f)
                return;

            bool hasHeavy = false;
            for (int i = 0; i < _candidates.Count && hasHeavy == false; i++)
                hasHeavy = _candidates[i].Tension >= floor - EPSILON;

            if (hasHeavy)
                _candidates.RemoveAll(candidate => candidate.Tension < floor - EPSILON);
        }

        private ThreatDefinition PickByWeight() {
            if (_candidates.Count == 0)
                return null;

            _candidateWeights.Clear();
            float totalWeight = 0f;
            for (int i = 0; i < _candidates.Count; i++) {
                float weight = ThreatWeightRule.Calculate(_candidates[i], _directorSignals);
                _candidateWeights.Add(weight);
                totalWeight += weight;
            }

            float roll = Random.value * totalWeight;
            for (int i = 0; i < _candidates.Count; i++) {
                roll -= _candidateWeights[i];
                if (roll <= 0f)
                    return _candidates[i];
            }

            return _candidates[_candidates.Count - 1];
        }
    }
}
