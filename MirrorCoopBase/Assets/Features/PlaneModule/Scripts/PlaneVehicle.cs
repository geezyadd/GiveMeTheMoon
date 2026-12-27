using Features.GrappleModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The plane itself, one on every peer (nothing of it is a network object). The pilot's peer flies it as a physical
    // body, so it bumps into rocks; every other peer places it where the pilot's poses say.
    public sealed class PlaneVehicle : MonoBehaviour {
        [SerializeField] private Rigidbody _body;
        [SerializeField] private PlaneArms _arms;
        [SerializeField] private RopeHandle _ropeHandle;
        [Tooltip("Where the pilot's body is kept. It moves with the plane but does not turn with it.")]
        [SerializeField] private Transform _seat;
        [Tooltip("What the pilot's camera turns around. It moves with the plane but does not turn with it.")]
        [SerializeField] private Transform _viewAnchor;
        [Tooltip("The propellers of all levels of detail; they spin around the plane's forward axis.")]
        [SerializeField] private Transform[] _propellers;
        [SerializeField] private float _propellerDegreesPerSecond = 1400f;
        [Tooltip("The body's limit, radians a second: a barrel roll together with a turn must fit in it.")]
        [SerializeField] private float _maxAngularSpeed = 20f;

        private PlaneFlight _flight;
        private Vector3 _seatOffset;
        private Quaternion _seatRotation = Quaternion.identity;
        private Quaternion _viewRotation = Quaternion.identity;

        public PlaneArms Arms => _arms;
        // The other players' ropes hold the plane here.
        public RopeHandle RopeHandle => _ropeHandle;
        // The pilot's peer: how far it leans into its turn, degrees, plus to the left.
        public float Bank => _flight.Bank;
        public Transform Seat => _seat;
        public Transform ViewAnchor => _viewAnchor;
        public Vector3 Velocity => _body.linearVelocity;
        public Vector3 BodyPosition => _body.position;
        public Quaternion BodyRotation => _body.rotation;

        private void Awake() =>
            _seatOffset = _seat.localPosition;

        private void Update() {
            foreach (Transform propeller in _propellers)
                propeller.Rotate(transform.forward, _propellerDegreesPerSecond * Time.deltaTime, Space.World);
        }

        public void HoldSeatRotation(Quaternion rotation) =>
            _seatRotation = rotation;

        public void HoldViewLevel(float yaw) =>
            _viewRotation = Quaternion.Euler(0f, yaw, 0f);

        // The pilot's peer.
        public void BeginFlight(PlaneFlightSettings settings) {
            _flight = new PlaneFlight(settings);
            _body.isKinematic = false;
            _body.maxAngularVelocity = _maxAngularSpeed;
            _body.linearVelocity = transform.forward * settings.Speed;
        }

        // Every other peer.
        public void BeginCopy() {
            _body.interpolation = RigidbodyInterpolation.None;
            _body.isKinematic = true;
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

        // Every frame on every other peer.
        public void Place(Pose pose, Vector3 velocity) {
            transform.SetPositionAndRotation(pose.position, pose.rotation);
            _ropeHandle.ReportPlaced(velocity);
        }

        public void Shift(Vector3 delta) {
            _body.position += delta;
            transform.position += delta;
        }

        // Every frame, after the plane has moved.
        public void LevelPoints() {
            _seat.SetPositionAndRotation(transform.TransformPoint(_seatOffset), _seatRotation);
            _viewAnchor.SetPositionAndRotation(transform.position, _viewRotation);
        }
    }
}
