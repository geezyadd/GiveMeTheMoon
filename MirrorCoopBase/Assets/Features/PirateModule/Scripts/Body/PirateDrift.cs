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
        private PirateDriftRegistry _pirates;
        private double _driftSince;
        private bool _hasLanding;
        private Bounds _landing;

        public bool IsDrifting => _isDrifting;
        public Vector3 Position => _drift.Body.Position;
        // Server: seconds since the drift began.
        public float DriftSeconds => (float)(NetworkTime.time - _driftSince);

        // Server: whether the drift may end here. With a landing set (the island the brain flies to) only over it, so a
        // pirate flying past another island does not drop onto it.
        public bool MayLandAt(Vector3 point) =>
            _hasLanding == false
            || (point.x >= _landing.min.x && point.x <= _landing.max.x && point.z >= _landing.min.z && point.z <= _landing.max.z);

        [Server]
        public void ServerSetLanding(Bounds island) {
            _landing = island;
            _hasLanding = true;
        }

        [Server]
        public void ServerClearLanding() =>
            _hasLanding = false;

        [Inject]
        private void InjectDependencies(ShipOverboardConfiguration shipOverboardConfiguration, PirateDriftRegistry pirates) {
            _shipOverboardConfiguration = shipOverboardConfiguration;
            _pirates = pirates;
        }

        public override void OnStartServer() =>
            _pirates.Add(this);

        public override void OnStopServer() =>
            _pirates.Remove(this);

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
