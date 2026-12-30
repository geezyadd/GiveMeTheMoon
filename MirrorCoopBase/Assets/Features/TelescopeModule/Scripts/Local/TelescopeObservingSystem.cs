using System;
using Features.CharacterMovableModule.Scripts.Models;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;
using Features.ConstellationSearchModule.Scripts.Core;
using Features.GrabModule.Scripts.Hold;
using Features.LoadingScreenModule.Contracts;
using Features.PlayerLifeModule.Scripts;
using Features.TelescopeModule.Core;
using Features.TelescopeModule.Models;
using Features.TelescopeModule.Network;
using UnityEngine;
using Zenject;

namespace Features.TelescopeModule.Local {
    // The local player at a telescope: their controls are blocked, they see only the sky and take part in the search;
    // their mouse turns the telescope. The view changes in the dark: the screen is covered for a moment on the way in and
    // out. Losing the telescope (thrown off, dead, its map gone) changes it back at once. Once anyone finds the
    // constellation, every used telescope turns exactly to it and stays on it (the finder's at once, the others' with the
    // server's answer), so all the observers see it light up, until the next search (or the end) gives them their
    // telescope back. A fixed telescope (a point's riddle) is only looked through: the mouse does not turn it and its
    // observer takes no part in the search; while it is locked, a short press does nothing and holding the interact
    // button gives up (the hold shows on the HUD's hold bar).
    public sealed class TelescopeObservingSystem : IInitializable, IDisposable, ITickable {
        private readonly LocalTelescopeModel _localTelescopeModel;
        private readonly TelescopeConfiguration _telescopeConfiguration;
        private readonly TelescopeInput _telescopeInput;
        private readonly TelescopeView _telescopeView;
        private readonly PlayerControlBlockModel _playerControlBlockModel;
        private readonly IPlayerLifeQuery _playerLifeQuery;
        private readonly ConstellationObservationModel _constellationObservationModel;
        private readonly IShownConstellationSearch _constellationSearchModel;
        private readonly IConstellationAimService _constellationAimService;
        private readonly ILoadingScreenService _loadingScreenService;
        private readonly ConstellationSearchRequests _constellationSearchRequests;
        private readonly HoldUseModel _holdUseModel;
        private readonly TelescopeGiveUpHold _giveUpHold;

        private Telescope _telescope;
        private TelescopeAim _aim;
        private TelescopeSteering _steering;
        private TelescopeVisitPhase _phase;
        // Grows with every visit, so a screen that goes dark late changes nothing in the next one.
        private int _visit;
        // What this player found in the running search; null when they found nothing. Known before the server's answer.
        private string _ownFind;

        public TelescopeObservingSystem(LocalTelescopeModel localTelescopeModel, TelescopeConfiguration telescopeConfiguration, TelescopeInput telescopeInput,
                                        TelescopeView telescopeView, PlayerControlBlockModel playerControlBlockModel, IPlayerLifeQuery playerLifeQuery,
                                        ConstellationObservationModel constellationObservationModel,
                                        IShownConstellationSearch constellationSearchModel, IConstellationAimService constellationAimService,
                                        ILoadingScreenService loadingScreenService, ConstellationSearchRequests constellationSearchRequests,
                                        HoldUseModel holdUseModel) {
            _localTelescopeModel = localTelescopeModel;
            _telescopeConfiguration = telescopeConfiguration;
            _telescopeInput = telescopeInput;
            _telescopeView = telescopeView;
            _playerControlBlockModel = playerControlBlockModel;
            _playerLifeQuery = playerLifeQuery;
            _constellationObservationModel = constellationObservationModel;
            _constellationSearchModel = constellationSearchModel;
            _constellationAimService = constellationAimService;
            _loadingScreenService = loadingScreenService;
            _constellationSearchRequests = constellationSearchRequests;
            _holdUseModel = holdUseModel;
            _giveUpHold = new TelescopeGiveUpHold(telescopeConfiguration.GiveUpHoldSeconds);
        }

        private bool IsAtTelescope => _phase != TelescopeVisitPhase.None;

        public void Initialize() {
            _localTelescopeModel.OnChanged += OnTelescopeChanged;
            _localTelescopeModel.OnLeaveRequested += OnLeaveRequested;
            _playerLifeQuery.OnLocalStateChanged += OnLifeStateChanged;
            _constellationSearchRequests.OnFound += OnOwnFind;
        }

        public void Dispose() {
            _localTelescopeModel.OnChanged -= OnTelescopeChanged;
            _localTelescopeModel.OnLeaveRequested -= OnLeaveRequested;
            _playerLifeQuery.OnLocalStateChanged -= OnLifeStateChanged;
            _constellationSearchRequests.OnFound -= OnOwnFind;
            if (IsAtTelescope)
                End();
        }

        public void Tick() {
            if (_phase != TelescopeVisitPhase.Observing)
                return;

            if (_telescope.IsLocked) {
                HoldToGiveUp();
                return;
            }

            ClearGiveUpHold();
            if (_telescopeInput.ConsumeLeaveRequest()) {
                Leave();
                return;
            }

            if (_telescope.IsFixed)
                return;

            RefreshGuide();
            _steering.Advance(_telescopeInput.ConsumeLookDegrees(), Time.deltaTime);
            _telescope.OwnerSetAim(_aim.Yaw, _aim.Pitch);
        }

        private void OnTelescopeChanged() {
            if (IsAtTelescope)
                End();
            if (_localTelescopeModel.Current != null)
                Begin(_localTelescopeModel.Current);
        }

        private void OnLeaveRequested() {
            if (_phase == TelescopeVisitPhase.Observing && _telescope.IsLocked == false)
                Leave();
        }

        private void OnLifeStateChanged(PlayerLifeState state) {
            if (IsAtTelescope && state != PlayerLifeState.Alive)
                _telescope.OwnerLeave();
        }

        private void OnOwnFind(string constellationId) {
            if (_phase == TelescopeVisitPhase.Observing)
                _ownFind = constellationId;
        }

        private void Begin(Telescope telescope) {
            _telescope = telescope;
            _aim = new TelescopeAim(_telescopeConfiguration.MinPitchDegrees, _telescopeConfiguration.MaxPitchDegrees);
            _aim.Set(telescope.ShownAim.x, telescope.ShownAim.y);
            _steering = new TelescopeSteering(_aim);
            _visit++;
            _playerControlBlockModel.Request(this);
            CoverFor(TelescopeVisitPhase.Entering, Observe);
        }

        private void Observe() {
            _phase = TelescopeVisitPhase.Observing;
            _telescopeView.Open(_telescope.Mount.Eye);
            _telescopeInput.Listen();
            if (_telescope.IsFixed == false)
                _constellationObservationModel.SetObserving(true);
        }

        private void Leave() {
            _telescopeInput.StopListening();
            CoverFor(TelescopeVisitPhase.Leaving, () => _telescope.OwnerLeave());
        }

        // A short press is dropped; only the held button counts.
        private void HoldToGiveUp() {
            _telescopeInput.ConsumeLeaveRequest();
            bool isGivenUp = _giveUpHold.Advance(_telescopeInput.IsLeaveHeld, Time.deltaTime);
            _holdUseModel.SetProgress(_giveUpHold.Progress);
            if (isGivenUp)
                GiveUp();
        }

        private void GiveUp() {
            ClearGiveUpHold();
            _telescopeInput.StopListening();
            CoverFor(TelescopeVisitPhase.Leaving, () => _telescope.OwnerGiveUp());
        }

        // The hold bar is shared with other holds: it is cleared only when this hold has filled it.
        private void ClearGiveUpHold() {
            if (_giveUpHold.Progress <= 0f)
                return;

            _giveUpHold.Reset();
            _holdUseModel.SetProgress(0f);
        }

        private void End() {
            ClearGiveUpHold();
            _phase = TelescopeVisitPhase.None;
            _telescope = null;
            _aim = null;
            _steering = null;
            _ownFind = null;
            _constellationObservationModel.SetObserving(false);
            _telescopeInput.StopListening();
            _telescopeView.Close();
            _playerControlBlockModel.Release(this);
        }

        // Goes on in the dark, unless this visit has gone on or ended in the meantime.
        private void CoverFor(TelescopeVisitPhase phase, Action change) {
            _phase = phase;
            int visit = _visit;
            _loadingScreenService.CoverBriefly(_telescopeConfiguration.CoverSeconds, _telescopeConfiguration.UncoverSeconds, () => {
                if (_visit == visit && _phase == phase)
                    change();
            });
        }

        private void RefreshGuide() {
            ConstellationSearchPhase phase = _constellationSearchModel.IsAvailable ? _constellationSearchModel.Phase : ConstellationSearchPhase.None;
            if (phase == ConstellationSearchPhase.None || _constellationSearchModel.ConstellationId != _ownFind)
                _ownFind = null;

            bool isGuided = _ownFind != null || phase == ConstellationSearchPhase.Found;
            if (isGuided == _steering.IsGuided)
                return;

            if (isGuided == false)
                _steering.Release();
            else if (_constellationAimService.TryGetDirection(_constellationSearchModel.ConstellationId, out Vector3 direction))
                _steering.Guide(TelescopeAim.FromDirection(_telescope.Mount.ToMount(direction)), _telescopeConfiguration.FoundTurnSeconds);
        }
    }
}
