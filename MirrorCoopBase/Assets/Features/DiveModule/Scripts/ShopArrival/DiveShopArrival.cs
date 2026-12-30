using Features.CutsceneModule;
using Features.DiveModule.Opening;
using Features.RunLogModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.ShopArrival {
    // The cutscene of the shop: the crew stands in a row on the platform and the trader's van flies in and lands in front
    // of it. Until then there is no shop.
    public sealed class DiveShopArrival : NetworkCutscene {
        [SerializeField] private DiveShopCraft _shop;
        [SerializeField] private DiveShopSound _sound;
        [Tooltip("Where the crew stands; the camera's places are in the space of this object.")]
        [SerializeField] private DiveOpeningPlaces _crew;
        [SerializeField] private DiveShopFlightShape _flight;
        [Tooltip("No rock of the field is put nearer to the middle of the van's way than this, metres.")]
        [SerializeField, Min(0f)] private float _wayRadius = 8f;
        [SerializeField] private CutsceneCameraMove _cameraMove;
        [Tooltip("The empty platform is there this long before the van starts, seconds.")]
        [SerializeField, Min(0f)] private float _emptySeconds = 1.2f;
        [Tooltip("The camera starts to glide to the player's view this long after the van has calmed down, seconds.")]
        [SerializeField, Min(0f)] private float _watchSeconds = 0.3f;
        [SerializeField, Min(0.1f)] private float _glideSeconds = 2f;
        [Tooltip("How far up the player looks when the controls come back, degrees.")]
        [SerializeField] private float _endLookUpDegrees = 3f;

        private IRunLog _runLog;
        private DiveShopFlight _way;
        private bool _isFlying;
        private bool _isLanded;

        private DiveShopFlight Way => _way ??= new DiveShopFlight(_flight, _shop.Place);
        private float LandedSeconds => _emptySeconds + Way.Seconds;

        protected override float Duration => LandedSeconds + _watchSeconds + _glideSeconds;

        [Inject]
        private void InjectRunLog(IRunLog runLog) =>
            _runLog = runLog;

        // Whether a ball is out of the van's way.
        public bool IsOffWay(Vector3 point, float radius) =>
            Way.DistanceToWay(point) > radius + _wayRadius;

        protected override void OnServerDark() =>
            _crew.ServerLineUp();

        protected override void OnPlayed(float seconds) {
            if (_isLanded || seconds < _emptySeconds)
                return;

            if (seconds >= LandedSeconds) {
                Land();
                return;
            }

            float flightSeconds = seconds - _emptySeconds;
            _shop.MoveTo(Way.At(flightSeconds));
            if (_isFlying == false) {
                _isFlying = true;
                _shop.TakeOff();
                _sound.TakeOff(flightSeconds);
            }

            _sound.Follow(flightSeconds, Way.EngineShareAt(flightSeconds));
        }

        protected override void OnOver() =>
            Land();

        protected override CutsceneFrame FrameAt(float seconds) {
            Transform crew = _crew.transform;
            return new CutsceneFrame(
                _cameraMove.At(new Pose(crew.position, crew.rotation), seconds),
                _cameraMove.FieldOfView,
                CutsceneHandOver.Weight(seconds - LandedSeconds - _watchSeconds, _glideSeconds),
                crew.eulerAngles.y,
                -_endLookUpDegrees);
        }

        private void Land() {
            if (_isLanded)
                return;

            _isLanded = true;
            _shop.Land();
            _sound.Silence();
            if (isServer)
                _runLog.Write("shop_landed", $"");
        }
    }
}
