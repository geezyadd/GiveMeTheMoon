using UnityEngine;

namespace Features.DroneModule.Look {
    // The drill drone's laser under its body: it turns to the rock and draws the beam there; idle, it looks ahead.
    public sealed class DroneLaserHead : MonoBehaviour {
        [Tooltip("Turns round the drone's up.")]
        [SerializeField] private Transform _yaw;
        [Tooltip("Under it: tilts down.")]
        [SerializeField] private Transform _pitch;
        [Tooltip("Where the beam starts.")]
        [SerializeField] private Transform _muzzle;
        [SerializeField] private LineRenderer _beam;
        [Tooltip("How far down it can look, degrees; it cannot look up.")]
        [SerializeField, Range(0f, 90f)] private float _maxPitch = 65f;
        [Tooltip("How far down it looks when idle, degrees.")]
        [SerializeField, Range(0f, 90f)] private float _idlePitch = 11f;
        [Tooltip("How fast it turns, per second.")]
        [SerializeField, Min(0.1f)] private float _turning = 10f;

        // The head looking straight ahead, in the drone's frame.
        private Quaternion _ahead;
        private float _yawNow;
        private float _pitchNow;

        public float MaxPitch => _maxPitch;

        private void Awake() =>
            _ahead = Quaternion.Inverse(transform.rotation) * _yaw.rotation;

        public void Show(bool isWorking, Vector3 point, float deltaTime) {
            float yaw = 0f;
            float pitch = _idlePitch;
            if (isWorking) {
                Vector3 to = transform.InverseTransformDirection(point - _pitch.position);
                yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                pitch = Mathf.Clamp(Mathf.Atan2(-to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg, 0f, _maxPitch);
            }

            float share = 1f - Mathf.Exp(-_turning * deltaTime);
            _yawNow = Mathf.LerpAngle(_yawNow, yaw, share);
            _pitchNow = Mathf.Lerp(_pitchNow, pitch, share);
            Quaternion yawTurn = transform.rotation * Quaternion.AngleAxis(_yawNow, Vector3.up);
            _yaw.rotation = yawTurn * _ahead;
            _pitch.rotation = yawTurn * Quaternion.AngleAxis(_pitchNow, Vector3.right) * _ahead;

            _beam.enabled = isWorking;
            if (isWorking == false)
                return;

            _beam.SetPosition(0, _muzzle.position);
            _beam.SetPosition(1, point);
        }
    }
}
