using Features.DiveModule.Opening;
using Features.DiveModule.ShopArrival;
using Features.DiveTutorialModule.Gathering.Generated;
using Features.GrappleModule;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;
using Zenject;

namespace Features.DiveTutorialModule.Gathering {
    // Server: once the first player comes near the platform the whole crew is called onto it, and the gathering is over
    // when everyone alive stood there together: then the shop flies in. Counts the server's own bodies and syncs how many are there. Not in a
    // run that starts at the shop.
    public sealed class DiveGathering : DiveGatheringBridge {
        [SerializeField] private DiveOpening _opening;
        [SerializeField] private OverboardArea _platform;
        [SerializeField] private DiveShopArrival _shopArrival;

        private DiveTutorialConfiguration _configuration;
        private IPlayerBodyRegistry _bodyRegistry;
        private DiveCrewPresence _presence;
        private float _togetherSeconds;

        [Inject]
        private void InjectDependencies(DiveTutorialConfiguration configuration, IPlayerBodyRegistry bodyRegistry,
                                        IShipOverboardRule overboardRule) {
            _configuration = configuration;
            _bodyRegistry = bodyRegistry;
            _presence = new DiveCrewPresence(bodyRegistry, _platform, overboardRule);
        }

        private void OnDestroy() =>
            _presence?.Dispose();

        private void Update() {
            // Until the opening is over the bodies may still be where the scene loaded them, by the platform.
            if (isServer == false || _presence == null || _opening.IsOver == false || _opening.IsSkipped
                || State.Phase == DiveGatheringPhase.Gathered)
                return;

            _presence.Count();
            int onPlatform = _presence.OnPlatform;
            int crew = _presence.Crew;
            bool isAnyoneNear = _presence.NearestDistance <= _configuration.GatheringStartDistance;
            _togetherSeconds = DiveGatheringRule.IsTogether(onPlatform, crew) ? _togetherSeconds + Time.deltaTime : 0f;
            DiveGatheringPhase phase = DiveGatheringRule.Next(State.Phase, isAnyoneNear, _togetherSeconds,
                _configuration.GatheringTogetherSeconds);
            Sync(new DiveGatheringState { Phase = phase, OnPlatform = onPlatform, Crew = crew });
            if (phase == DiveGatheringPhase.Gathered)
                BeginShopArrival();
        }

        // Without the ropes: one still hooked would drag its player out of the row.
        private void BeginShopArrival() {
            foreach (PlayerLifeBody body in _bodyRegistry.ServerBodies)
                if (body != null && body.TryGetComponent(out PlayerGrapple grapple))
                    grapple.ServerRelease("gathered");

            _shopArrival.ServerPlay();
        }

        private void Sync(DiveGatheringState state) {
            DiveGatheringState shown = State;
            if (state.Phase != shown.Phase || state.OnPlatform != shown.OnPlatform || state.Crew != shown.Crew)
                ServerSetState(state);
        }
    }
}
