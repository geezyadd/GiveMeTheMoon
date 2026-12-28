using System;
using System.Collections.Generic;
using System.Linq;
using Features.CharacterMovableModule.Scripts;
using Features.DebugModule.Contracts;
using Features.DioramaModule.Cartridge;
using Features.PlayerLifeModule.Scripts;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // On the server: puts the next cartridge on the island and sends the yellow plane past the shop once the most upgraded player is
    // far enough (YellowPlaneCallRule), and again until somebody has fetched it.
    public sealed class YellowPlaneCalls : NetworkBehaviour {
        [SerializeField] private YellowPlane _plane;
        [Tooltip("In the scene: the cartridges in the order it brings them.")]
        [SerializeField] private DioramaCartridge[] _cartridges = Array.Empty<DioramaCartridge>();

        private PlaneConfiguration _configuration;
        private UpgradeCatalog _catalog;
        private int _offered;
        private float _secondsGone;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IDebugActionRegistry _debugActions;
        private IDisposable _debugAction;

        [Inject]
        private void InjectDebugActions(IDebugActionRegistry debugActions) =>
            _debugActions = debugActions;
#endif

        public bool IsCartridgeOnIsland => _cartridges.Any(cartridge => cartridge.IsOnIsland);

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, UpgradeCatalog catalog) {
            _configuration = configuration;
            _catalog = catalog;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override void OnStartServer() =>
            _debugAction = _debugActions.Register(new DebugActionDefinition(DebugSections.FLIGHT, "Yellow plane: fly past",
                "The yellow plane flies past the shop's platform to the island, where the next cartridge is, circles there until it is taken and flies back; hook it with the rope. Only the host.",
                () => null, ServerCall));

        public override void OnStopServer() =>
            _debugAction?.Dispose();
#endif

        private void Update() {
            if (isServer == false)
                return;

            _secondsGone = _plane.IsFlying ? 0f : _secondsGone + Time.deltaTime;
            if (_plane.IsFlying || IsAnybodyNearShop() == false)
                return;

            bool isOneOnIsland = IsCartridgeOnIsland;
            YellowPlaneCallSettings settings = _configuration.YellowCalls;
            if (YellowPlaneCallRule.IsNextDue(_offered, _cartridges.Length, isOneOnIsland, ShareOfBest(), settings)
                || YellowPlaneCallRule.IsAgainDue(isOneOnIsland, _secondsGone, settings))
                ServerCall();
        }

        // With no cartridge on the island it brings the next one, while there are any.
        [Server]
        private void ServerCall() {
            if (IsCartridgeOnIsland == false && _offered < _cartridges.Length)
                _cartridges[_offered++].ServerOffer();

            _plane.ServerFlyPast();
        }

        [Server]
        public DioramaCartridgeState[] ServerGetCartridges() =>
            _cartridges.Select(cartridge => cartridge.ServerGetState()).ToArray();

        // A saved run goes on: the cartridges are as they were, one still on the island is flown to again.
        [Server]
        public void ServerRestore(IReadOnlyList<DioramaCartridgeState> states) {
            for (int i = 0; i < Mathf.Min(states.Count, _cartridges.Length); i++)
                _cartridges[i].ServerRestore(states[i]);

            _offered = states.Take(_cartridges.Length).Count(state => state != DioramaCartridgeState.NotOffered);
        }

        private float ShareOfBest() {
            float best = 0f;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && connection.identity.TryGetComponent(out PlayerUpgrades upgrades))
                    best = Mathf.Max(best, UpgradeProgress.ShareOf(upgrades, _catalog, _configuration.YellowCalls.NotCounted));

            return best;
        }

        private bool IsAnybodyNearShop() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                NetworkIdentity player = connection.identity;
                if (player != null && player.TryGetComponent(out CharacterMovableBase movable)
                    && Vector3.Distance(movable.DrivenBody.Position, _plane.transform.position) <= _configuration.YellowCalls.SeenWithin
                    && (player.TryGetComponent(out PlayerLifeBody life) == false || life.LifeState != PlayerLifeState.Dead))
                    return true;
            }

            return false;
        }
    }
}
