using System;
using System.Collections.Generic;
using System.Linq;
using Features.DebugModule.Contracts;
using Features.DioramaModule.Cartridge;
using Features.DiveModule.Opening;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // On the server: once the most upgraded player is far enough (YellowPlaneCallRule) it puts the next cartridge on the island and
    // sends the yellow plane past the shop, again and again until somebody has fetched it. Well before the first one the plane flies past only to leave its
    // note, and the island appears with the flight after that.
    public sealed class YellowPlaneCalls : NetworkBehaviour {
        [SerializeField] private YellowPlane _plane;
        [Tooltip("In the scene: where it takes the crew.")]
        [SerializeField] private YellowPlaneIsland _island;
        [Tooltip("In the scene: the cartridges in the order it brings them.")]
        [SerializeField] private DioramaCartridge[] _cartridges = Array.Empty<DioramaCartridge>();

        private PlaneConfiguration _configuration;
        private UpgradeCatalog _catalog;
        private DiveStartConfiguration _startConfiguration;
        private int _offered;
        private bool _isIntroduced;
        private float _secondsGone;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IDebugActionRegistry _debugActions;
        private IDisposable _debugAction;

        [Inject]
        private void InjectDebugActions(IDebugActionRegistry debugActions) =>
            _debugActions = debugActions;
#endif

        public bool IsIslandThere => _island.IsThere;
        public bool IsCartridgeOnIsland => _cartridges.Any(cartridge => cartridge.IsOnIsland);

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, UpgradeCatalog catalog, DiveStartConfiguration startConfiguration) {
            _startConfiguration = startConfiguration;
            _configuration = configuration;
            _catalog = catalog;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override void OnStartServer() =>
            _debugAction = _debugActions.Register(new DebugActionDefinition(DebugSections.FLIGHT, "Yellow plane: fly past",
                "The first time the yellow plane only flies past far off and leaves its note; it comes for the crew by itself later, or press again. Then it flies past slowly to the island, where the next cartridge is, circles there until it is taken and flies back; hook it with the rope. Only the host.",
                () => null, ServerCallNow));

        public override void OnStopServer() =>
            _debugAction?.Dispose();
#endif

        private void Update() {
            if (isServer == false)
                return;

            // For testing: the crew starts on the island, so the first cartridge is there at once.
            if (_startConfiguration.StartsAtCartridgeIsland && _offered == 0)
                ServerCall();

            _secondsGone = _plane.IsFlying ? 0f : _secondsGone + Time.deltaTime;
            if (_plane.IsFlying || IsAnybodyNearShop() == false)
                return;

            bool isOneOnIsland = IsCartridgeOnIsland;
            YellowPlaneCallSettings settings = _configuration.YellowCalls;
            bool isDue = _offered > 0
                ? YellowPlaneCallRule.IsNextDue(_offered, _cartridges.Length, isOneOnIsland, ShareOfBest(), settings)
                    || YellowPlaneCallRule.IsAgainDue(isOneOnIsland, _secondsGone, settings)
                : _isIntroduced
                    ? YellowPlaneCallRule.IsFirstDue(_cartridges.Length, ShareOfBest(), _secondsGone, settings) && IsIslandClear()
                    : YellowPlaneCallRule.IsIntroDue(_offered, ShareOfBest(), settings);
            if (isDue)
                ServerCallNow();
        }

        // Nobody is so near that they would see the island come.
        private bool IsIslandClear() =>
            _island.IsThere || YellowPlaneCrew.CountNear(_plane.IslandPosition, _configuration.YellowCalls.IslandClearWithin) == 0;

        [Server]
        private void ServerCallNow() {
            if (_offered > 0 || _isIntroduced) {
                ServerCall();
                return;
            }

            _isIntroduced = true;
            _plane.ServerFlyIntro();
        }

        // With no cartridge on the island it brings the next one, while there are any.
        [Server]
        private void ServerCall() {
            if (IsCartridgeOnIsland == false && _offered < _cartridges.Length)
                _cartridges[_offered++].ServerOffer();
            _island.ServerAppear();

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
            if (_offered > 0)
                _island.ServerAppear();
        }

        private float ShareOfBest() {
            float best = 0f;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && connection.identity.TryGetComponent(out PlayerUpgrades upgrades))
                    best = Mathf.Max(best, UpgradeProgress.ShareOf(upgrades, _catalog, _configuration.YellowCalls.NotCounted));

            return best;
        }

        private bool IsAnybodyNearShop() =>
            YellowPlaneCrew.CountNear(_plane.transform.position, _configuration.YellowCalls.SeenWithin) > 0;
    }
}
