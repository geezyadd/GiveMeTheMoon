using Features.GrappleModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The plane itself, one on every peer (nothing of it is a network object). The pilot's peer flies it as a physical
    // body, so it bumps into rocks; every other peer places it where the pilot's poses say.
    public sealed class PlaneVehicle : MonoBehaviour {
        [SerializeField] private Rigidbody _body;
        [SerializeField] private PlaneArms _arms;
        [SerializeField] private RopeHandle _ropeHandle;
        [Tooltip("Where the pilot's hips are.")]
        [SerializeField] private Transform _seat;
        [Tooltip("On its back at the edge of the cabin: the feet stand here before the player hops in.")]
        [SerializeField] private Transform _standPoint;
        [Tooltip("What the pilot's camera turns around. It moves with the plane but does not turn with it.")]
        [SerializeField] private Transform _viewAnchor;
        [Tooltip("All that is seen of the plane, and the seat: as it takes off these go on smoothly while the body gets going.")]
        [SerializeField] private Transform[] _seenParts;
        [Tooltip("The propellers of all levels of detail; they spin around the plane's forward axis.")]
        [SerializeField] private Transform[] _propellers;
        [SerializeField] private float _propellerDegreesPerSecond = 1400f;
        [Tooltip("The body's limit, radians a second: a barrel roll together with a turn must fit in it.")]
        [SerializeField] private float _maxAngularSpeed = 20f;

        private PlaneFlight _flight;
        private PlaneTakeOffEase _takeOff;
        private RigidbodyInterpolation _interpolation;
        private Vector3 _flyAwayVelocity;
        private int _flyAwayFrame;
        private Quaternion _viewRotation = Quaternion.identity;

        public PlaneArms Arms => _arms;
        // The other players' ropes hold the plane here.
        public RopeHandle RopeHandle => _ropeHandle;
        // The pilot's peer: how far it leans into its turn, degrees, plus to the left.
        public float Bank => _flight.Bank;
        public Transform Seat => _seat;
        public Transform StandPoint => _standPoint;
        public Transform ViewAnchor => _viewAnchor;
        public Vector3 Velocity => _body.linearVelocity;
        public Vector3 BodyPosition => _body.position;
        public Quaternion BodyRotation => _body.rotation;

        private void Awake() =>
            _interpolation = _body.interpolation;

        private void Update() {
            foreach (Transform propeller in _propellers)
                propeller.Rotate(transform.forward, _propellerDegreesPerSecond * Time.deltaTime, Space.World);

            // In the frame it is let go it is already where it belongs.
            if (Time.frameCount != _flyAwayFrame)
                transform.position += _flyAwayVelocity * Time.deltaTime;
        }

        public void HoldViewLevel(float yaw) =>
            _viewRotation = Quaternion.Euler(0f, yaw, 0f);

        // Every peer, on its way to the player: placed by Place, it goes through things and pushes nothing.
        public void BeginApproach() {
            _body.interpolation = RigidbodyInterpolation.None;
            _body.isKinematic = true;
            _body.detectCollisions = false;
        }

        // The pilot's peer.
        public void BeginFlight(PlaneFlightSettings settings) {
            _flight = new PlaneFlight(settings);
            _ropeHandle.ReportPlaced(Vector3.zero);
            _body.position = transform.position;
            _body.rotation = transform.rotation;
            _body.interpolation = _interpolation;
            _body.detectCollisions = true;
            _body.isKinematic = false;
            _body.maxAngularVelocity = _maxAngularSpeed;
            _body.linearVelocity = transform.forward * settings.Speed;
            _takeOff = new PlaneTakeOffEase(transform, _seenParts, _body.linearVelocity);
        }

        // Every other peer.
        public void BeginCopy() =>
            _body.detectCollisions = true;

        // Every peer: the pilot is out, the empty plane goes straight on and is gone.
        public void FlyAway(Vector3 velocity, float seconds) {
            // Without the interpolation it would jump from where it is drawn to where its body is.
            transform.GetPositionAndRotation(out Vector3 position, out Quaternion rotation);
            BeginApproach();
            transform.SetPositionAndRotation(position, rotation);
            // The plane has turned since the last frame and took the view along; nobody levels it after this.
            LevelView();
            _flyAwayVelocity = velocity;
            _flyAwayFrame = Time.frameCount;
            Destroy(gameObject, seconds);
        }

        // A physics step on the pilot's peer.
        public void Fly(Quaternion view, float rollSide, float deltaTime) {
            Quaternion next = _flight.Turn(_body.rotation, view, rollSide, deltaTime);
            (next * Quaternion.Inverse(_body.rotation)).ToAngleAxis(out float degrees, out Vector3 axis);
            if (degrees > 180f)
                degrees -= 360f;

            bool isTurning = Mathf.Abs(degrees) > 0.0001f;
            _body.angularVelocity = isTurning ? axis * (degrees * Mathf.Deg2Rad / deltaTime) : Vector3.zero;
            _body.linearVelocity = _flight.Drive(_body.linearVelocity, next, deltaTime);
        }

        // Every frame on its way to the player, and in flight on every peer but the pilot's.
        public void Place(Pose pose, Vector3 velocity) {
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            _ropeHandle.ReportPlaced(velocity);
        }

        public void Shift(Vector3 delta) {
            _takeOff?.Shift(delta);
            _body.position += delta;
            transform.position += delta;
        }

        // Every frame, after the plane has moved.
        public void LevelView() {
            _takeOff?.Step(Time.deltaTime);
            Vector3 ahead = _takeOff?.Offset ?? Vector3.zero;
            if (_takeOff != null && _takeOff.IsOver)
                _takeOff = null;

            _viewAnchor.SetPositionAndRotation(transform.position + ahead, _viewRotation);
        }
    }
}
