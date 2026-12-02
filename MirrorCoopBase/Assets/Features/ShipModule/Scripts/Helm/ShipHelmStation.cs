using System;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.LoadingScreenModule.Contracts;
using Features.NetworkModelModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ShipModule.Scripts.Helm {
    // The helm's slot view as a seat station. On the seated owner's peer the move stick's sideways axis (A / D) steers:
    // the host's flight reads it at once, a client sends it to the server through its rider (HelmSteer decides when).
    // That peer sees the whole ship from afar (IGameCameraService.BeginShipView) until the pilot stands up; the camera
    // cuts to it and back behind a brief black screen. Pressing to sit down or stand up here covers the screen first and
    // sends the request in the dark, so the pilot's jump to the seat is hidden as well.
    public sealed class ShipHelmStation : MonoBehaviour, ISeatStation, ISeatStationOwnerInput, IShipSteeringStation,
                                          ISeatStationCoveredUse {
        private readonly HelmSteer _steer = new HelmSteer();

        private CharacterInputBuffer _characterInputBuffer;
        private ShipFlightSettings _shipFlightSettings;
        private IGameCameraService _gameCameraService;
        private ILoadingScreenService _loadingScreenService;

        private ShipBase _ship;
        private ShipRider _occupantRider;
        private bool _hasShipView;
        private bool _isDestroyed;

        public bool HasPilot => _steer.HasPilot;
        public bool IsSteeredByLocalPlayer => _steer.IsOccupantLocal;

        [Inject]
        private void InjectDependencies(CharacterInputBuffer characterInputBuffer, ShipFlightSettings shipFlightSettings,
                                        IGameCameraService gameCameraService, ILoadingScreenService loadingScreenService) {
            _characterInputBuffer = characterInputBuffer;
            _shipFlightSettings = shipFlightSettings;
            _gameCameraService = gameCameraService;
            _loadingScreenService = loadingScreenService;
        }

        private void Awake() =>
            _ship = GetComponentInParent<ShipBase>();

        // The helm going away (a map change) ends the view at once, without a cover of its own.
        private void OnDestroy() {
            _isDestroyed = true;
            Exit();
        }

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

        // The seat's answer turns the view (RefreshShipView), which ends the hold and uncovers; no answer, the hold ends.
        public void OwnerUseCovered(Action send) =>
            _loadingScreenService.CoverBriefly(_shipFlightSettings.HelmViewCoverSeconds,
                _shipFlightSettings.HelmSeatAnswerWaitSeconds, _shipFlightSettings.HelmViewUncoverSeconds, send);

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
            if (_isDestroyed) {
                ApplyShipView();
                return;
            }

            _loadingScreenService.CoverBriefly(
                _shipFlightSettings.HelmViewCoverSeconds, _shipFlightSettings.HelmViewUncoverSeconds, ApplyShipView);
        }

        // Called in the dark, maybe after a quick stand-up or sit-down: the view follows what is wanted by then.
        private void ApplyShipView() {
            if (_hasShipView && _isDestroyed == false)
                _gameCameraService.BeginShipView(_ship.GetComponentInChildren<ShipViewAnchor>().transform);
            else
                _gameCameraService.EndShipView();
        }

        private float OwnerStick() =>
            _characterInputBuffer.MoveStick.x;
    }
}
