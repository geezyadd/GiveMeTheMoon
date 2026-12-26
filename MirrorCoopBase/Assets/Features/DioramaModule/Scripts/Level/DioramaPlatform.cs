using Features.FloatingControllerModule;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // A thing of the level as a moving platform (the crate, the cube's raft): whoever stands on it is carried along (ICarrier). It is moved every physics step,
    // also when it stands still, so its two poses always say how far this step takes it.
    public sealed class DioramaPlatform : MonoBehaviour, ICarrier {
        // A body on it that stands lower than this over the top still counts: a foot sinks in a little.
        private const float TOP_SLACK = 0.1f;

        [SerializeField] private NetworkIdentity _level;
        [SerializeField] private Rigidbody _body;
        [SerializeField] private BoxCollider _collider;
        [Tooltip("How high above the top a body still rides along, metres (a jump).")]
        [SerializeField, Min(0.5f)] private float _rideHeight = 3.5f;

        private readonly Collider[] _above = new Collider[16];

        public uint CarrierId => _level.netId;
        public Pose PoseBefore { get; private set; }
        public Pose PoseNow { get; private set; }
        public Quaternion DrawnRotation => transform.rotation;
        public Vector3 DrawnPosition => transform.position;

        private Vector3 HalfSize => _collider.size * 0.5f;

        private void Awake() =>
            Place(transform.position, transform.rotation);

        public bool Holds(Vector3 worldPoint) {
            Vector3 local = CarrierMotion.ToLocalPoint(PoseBefore, worldPoint) - _collider.center;
            Vector3 half = HalfSize;
            return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.z) <= half.z
                && local.y >= half.y - TOP_SLACK && local.y <= half.y + _rideHeight;
        }

        // At once, carrying nobody along.
        public void Place(Vector3 position, Quaternion rotation) {
            PoseBefore = PoseNow = new Pose(position, rotation);
            transform.SetPositionAndRotation(position, rotation);
            _body.position = position;
            _body.rotation = rotation;
        }

        // Once every physics step.
        public void Move(Vector3 position, Quaternion rotation) {
            PoseBefore = PoseNow;
            PoseNow = new Pose(position, rotation);
            _body.MovePosition(position);
            _body.MoveRotation(rotation);
        }

        // Whether a body stands on it or is just above it. Every peer sees that by itself, its copies of the others too.
        public bool IsRidden() {
            Vector3 half = new(HalfSize.x, _rideHeight * 0.5f, HalfSize.z);
            Vector3 middle = _collider.center + Vector3.up * (HalfSize.y + half.y + TOP_SLACK);
            int count = Physics.OverlapBoxNonAlloc(CarrierMotion.ToWorldPoint(PoseNow, middle), half, _above,
                PoseNow.rotation, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (_above[i].attachedRigidbody != null && _above[i].attachedRigidbody != _body)
                    return true;

            return false;
        }
    }
}
