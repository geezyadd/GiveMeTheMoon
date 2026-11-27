using Features.CharacterMovableModule.Scripts.Drift;
using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Body {
    // A pirate drifting in open space, on every peer. The server decides when it starts and ends (PirateDriftSystem,
    // the same rule as loose items); the synced flag tells every peer, and each peer drifts the body it simulates
    // (CharacterDrift: the server the pirate itself, the clients their copies), like a player overboard, with the same
    // drift numbers.
    public sealed class PirateDrift : NetworkBehaviour {
        [SerializeField] private CharacterDrift _drift;

        [SyncVar(hook = nameof(OnDriftingChanged))]
        private bool _isDrifting;

        private ShipOverboardConfiguration _shipOverboardConfiguration;
        private double _driftSince;

        public bool IsDrifting => _isDrifting;
        public Vector3 Position => _drift.Body.Position;
        // Server: seconds since the drift began.
        public float DriftSeconds => (float)(NetworkTime.time - _driftSince);

        [Inject]
        private void InjectDependencies(ShipOverboardConfiguration shipOverboardConfiguration) =>
            _shipOverboardConfiguration = shipOverboardConfiguration;

        public override void OnStartClient() =>
            Show(_isDrifting);

        public override void OnStopClient() =>
            Show(false);

        [Server]
        public void ServerBegin() {
            _driftSince = NetworkTime.time;
            _isDrifting = true;
            Show(true);
        }

        [Server]
        public void ServerEnd() {
            _isDrifting = false;
            Show(false);
        }

        private void Show(bool isDrifting) {
            if (isDrifting)
                _drift.Begin(_shipOverboardConfiguration.Drift);
            else
                _drift.End();
        }

        private void OnDriftingChanged(bool previous, bool current) =>
            Show(current);
    }
}
