using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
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

        private readonly Dictionary<PlayerLifeBody, CharacterMovableBase> _movables = new();
        private DiveTutorialConfiguration _configuration;
        private IPlayerBodyRegistry _bodyRegistry;
        private DivePlatformPresence _presence;
        private float _togetherSeconds;

        [Inject]
        private void InjectDependencies(DiveTutorialConfiguration configuration, IPlayerBodyRegistry bodyRegistry,
                                        IShipOverboardRule overboardRule) {
            _configuration = configuration;
            _bodyRegistry = bodyRegistry;
            _presence = new DivePlatformPresence(_platform, overboardRule);
            _bodyRegistry.OnServerBodyRemoved += Forget;
        }

        private void OnDestroy() {
            if (_bodyRegistry != null)
                _bodyRegistry.OnServerBodyRemoved -= Forget;
        }

        private void Update() {
            // Until the opening is over the bodies may still be where the scene loaded them, by the platform.
            if (isServer == false || _presence == null || _opening.IsOver == false || _opening.IsSkipped
                || State.Phase == DiveGatheringPhase.Gathered)
                return;

            int crew = 0;
            int onPlatform = 0;
            bool isAnyoneNear = false;
            foreach (PlayerLifeBody body in _bodyRegistry.ServerBodies) {
                if (body == null || body.LifeState != PlayerLifeState.Alive)
                    continue;

                CharacterMovableBase movable = ReadMovable(body);
                crew++;
                onPlatform += _presence.IsOn(movable) ? 1 : 0;
                isAnyoneNear |= _platform.DistanceTo(movable.DrivenBody.Position) <= _configuration.GatheringStartDistance;
            }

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

        private CharacterMovableBase ReadMovable(PlayerLifeBody body) {
            if (_movables.TryGetValue(body, out CharacterMovableBase movable) == false) {
                movable = body.GetComponent<CharacterMovableBase>();
                _movables.Add(body, movable);
            }

            return movable;
        }

        private void Forget(PlayerLifeBody body) =>
            _movables.Remove(body);
    }
}
