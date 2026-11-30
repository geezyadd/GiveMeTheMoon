using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.NetworkModelModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShipModule.Scripts.Helm {
    // The helm's slot view as a seat station. On the seated owner's peer the move stick's sideways axis (A / D) steers:
    // the host's flight reads it at once, a client sends it to the server through its rider (HelmSteer decides when).
    // That peer sees the whole ship from afar (IGameCameraService.BeginShipView) until the pilot stands up.
    public sealed class ShipHelmStation : MonoBehaviour, ISeatStation, ISeatStationOwnerInput, IShipSteeringStation {
        private readonly HelmSteer _steer = new HelmSteer();

        private CharacterInputBuffer _characterInputBuffer;
        private ShipFlightSettings _shipFlightSettings;
        private IGameCameraService _gameCameraService;

        private ShipBase _ship;
        private ShipRider _occupantRider;
        private bool _hasShipView;

        public bool HasPilot => _steer.HasPilot;
        public bool IsSteeredByLocalPlayer => _steer.IsOccupantLocal;

        [Inject]
        private void InjectDependencies(CharacterInputBuffer characterInputBuffer, ShipFlightSettings shipFlightSettings,
                                        IGameCameraService gameCameraService) {
            _characterInputBuffer = characterInputBuffer;
            _shipFlightSettings = shipFlightSettings;
            _gameCameraService = gameCameraService;
        }

        private void Awake() =>
            _ship = GetComponentInParent<ShipBase>();

        private void OnDestroy() =>
            Exit();

        private void Update() {
            if (_steer.HasPilot && _occupantRider == null)
                TryTakeOccupant();

            if (_steer.TryTakeSendTurn(NetworkServer.active, Time.unscaledTimeAsDouble, _shipFlightSettings.HelmSteerSendSeconds))
                _occupantRider.OwnerSendSeatInput(OwnerStick());
        }

        public void Enter(PlayerKey occupant) {
            Exit();
            _steer.Enter(occupant);
            TryTakeOccupant();
        }

        public void Exit() {
            _steer.Exit();
            _occupantRider = null;
            RefreshShipView();
        }

        public void ServerReceiveOwnerInput(float value) =>
            _steer.ServerReceive(value);

        public float ReadSteer() =>
            _steer.Read(OwnerStick());

        // The pilot's player object may spawn on this peer after the seat state (a late join), or be gone with its
        // player: taken when it is there.
        private void TryTakeOccupant() {
            bool isFound = _ship.Riders.TryFindByKey(_steer.Occupant, out _occupantRider);
            _steer.TakeOccupant(isFound && _occupantRider.isOwned);
            RefreshShipView();
        }

        private void RefreshShipView() {
            bool isWanted = IsSteeredByLocalPlayer;
            if (isWanted == _hasShipView)
                return;

            _hasShipView = isWanted;
            if (isWanted)
                _gameCameraService.BeginShipView(_ship.GetComponentInChildren<ShipViewAnchor>().transform);
            else
                _gameCameraService.EndShipView();
        }

        private float OwnerStick() =>
            _characterInputBuffer.MoveStick.x;
    }
}
