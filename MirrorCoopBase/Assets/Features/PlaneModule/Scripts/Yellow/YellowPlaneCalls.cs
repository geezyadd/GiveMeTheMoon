using System;
using System.Collections.Generic;
using System.Linq;
using Features.DebugModule.Contracts;
using Features.DioramaModule.Cartridge;
using Features.DiveModule.Opening;
using Features.DiveModule.Progress.Generated;
using Features.DiveModule.Sectors;
using Features.PlaneModule.Yellow.Note;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // On the server: once the player with the most experience has enough of it (YellowPlaneCallRule), as for the shop's goods, it puts the next cartridge on the island and
    // sends the yellow plane past the shop with a note about it. One flight and one note for each cartridge.
    public sealed class YellowPlaneCalls : NetworkBehaviour {
        [SerializeField] private YellowPlane _plane;
        [Tooltip("In the scene: leads the crew to the island.")]
        [SerializeField] private YellowPlaneNote _note;
        [Tooltip("In the scene: where the cartridges wait.")]
        [SerializeField] private YellowPlaneIsland _island;
        [Tooltip("In the scene: the cartridges in the order its notes tell of them.")]
        [SerializeField] private DioramaCartridge[] _cartridges = Array.Empty<DioramaCartridge>();

        private PlaneConfiguration _configuration;
        private DiveSectorsConfiguration _sectors;
        private IReadOnlyDiveProgressModel _progress;
        private DiveStartConfiguration _startConfiguration;
        private int _offered;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IDebugActionRegistry _debugActions;
        private IDisposable _debugAction;

        [Inject]
        private void InjectDebugActions(IDebugActionRegistry debugActions) =>
            _debugActions = debugActions;
#endif

        // On every peer: the crew has taken the note, and what it tells of is still on the island.
        public bool IsCrewCalled => _note.IsTaken && IsCartridgeOnIsland;

        private bool IsCartridgeOnIsland => _cartridges.Any(cartridge => cartridge.IsOnIsland);

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, DiveSectorsConfiguration sectors, IReadOnlyDiveProgressModel progress,
                                        DiveStartConfiguration startConfiguration) {
            _startConfiguration = startConfiguration;
            _configuration = configuration;
            _sectors = sectors;
            _progress = progress;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public override void OnStartServer() =>
            _debugAction = _debugActions.Register(new DebugActionDefinition(DebugSections.FLIGHT, "Yellow plane: fly past",
                "Puts the next cartridge on the island and sends the yellow plane past the shop with the note about it, whatever the experience. Not while a cartridge is still on the island. Only the host.",
                () => null, ServerCallNext));

        public override void OnStopServer() =>
            _debugAction?.Dispose();
#endif

        private void Update() {
            if (isServer == false)
                return;

            // For testing: the crew starts on the island, so the first cartridge is there at once and nobody needs a note.
            if (_startConfiguration.StartsAtCartridgeIsland && _offered == 0) {
                ServerOfferNext();
                _note.ServerMarkTaken();
            }

            if (_plane.IsFlying == false && IsAnybodyNearShop() && IsIslandClear()
                && YellowPlaneCallRule.IsNextDue(_offered, IsCartridgeOnIsland, _progress.Experience, _sectors.CartridgeExperience,
                    _sectors.CrewFactor(_progress.Crew)))
                ServerCallNext();
        }

        // Nobody is so near that they would see the island come.
        private bool IsIslandClear() =>
            _island.IsThere || YellowPlaneCrew.IsAnybodyNear(_plane.IslandPosition, _configuration.YellowCalls.IslandClearWithin) == false;

        [Server]
        private void ServerCallNext() {
            if (_plane.IsFlying || IsCartridgeOnIsland || _offered >= _cartridges.Length)
                return;

            ServerOfferNext();
            _note.ServerTakeAway();
            _plane.ServerFlyPast();
        }

        [Server]
        private void ServerOfferNext() {
            _cartridges[_offered++].ServerOffer();
            _island.ServerAppear();
        }

        [Server]
        public DioramaCartridgeState[] ServerGetCartridges() =>
            _cartridges.Select(cartridge => cartridge.ServerGetState()).ToArray();

        // A saved run goes on: the cartridges are as they were. Whether the note about one still on the island was taken is not
        // saved: the island is marked then.
        [Server]
        public void ServerRestore(IReadOnlyList<DioramaCartridgeState> states) {
            for (int i = 0; i < Mathf.Min(states.Count, _cartridges.Length); i++)
                _cartridges[i].ServerRestore(states[i]);

            _offered = states.Take(_cartridges.Length).Count(state => state != DioramaCartridgeState.NotOffered);
            if (_offered > 0)
                _island.ServerAppear();
            if (IsCartridgeOnIsland)
                _note.ServerMarkTaken();
        }

        private bool IsAnybodyNearShop() =>
            YellowPlaneCrew.IsAnybodyNear(_plane.transform.position, _configuration.YellowCalls.SeenWithin);
    }
}
