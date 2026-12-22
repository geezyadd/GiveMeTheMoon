using Mirror;
using UnityEngine;

namespace Features.DroneModule {
    // A drone's body: the server flies it (its network transform carries it to every peer) and says what it is busy
    // with; every peer shows that: a beam to the rock it drills, a crystal under it while it carries some.
    public sealed class DiveDrone : NetworkBehaviour {
        [Tooltip("The highest speed, m/s.")]
        [SerializeField, Min(0.1f)] private float _speed = 16f;
        [Tooltip("How fast the velocity turns to the wanted one, per second.")]
        [SerializeField, Min(0.1f)] private float _steering = 3f;
        [Tooltip("The beam drawn to the rock it drills (off when idle).")]
        [SerializeField] private LineRenderer _beam;
        [Tooltip("Shown while it carries crystals.")]
        [SerializeField] private GameObject _cargo;
        [Tooltip("Turned round its forward axis while it works.")]
        [SerializeField] private Transform _spinner;

        [SyncVar] private bool _isWorking;
        [SyncVar] private Vector3 _workPoint;
        [SyncVar] private bool _isCarrying;

        private Vector3 _velocity;

        public Vector3 Position => transform.position;

        // Server: flies toward the point and slows down near it; true once within stopMeters.
        [Server]
        public bool FlyTo(Vector3 point, float stopMeters, float deltaTime) {
            Vector3 toPoint = point - transform.position;
            float distance = toPoint.magnitude;
            if (distance <= stopMeters) {
                Steer(Vector3.zero, deltaTime);
                return true;
            }

            float speed = Mathf.Min(_speed, (distance - stopMeters) * 2f + 1f);
            Steer(toPoint / distance * speed, deltaTime);
            return false;
        }

        // Server: hangs about the point, slowly going round it.
        [Server]
        public void Hover(Vector3 point, float radius, float deltaTime) {
            float angle = (float)NetworkTime.time * 0.3f + netId;
            Vector3 spot = point + new Vector3(Mathf.Cos(angle), 0.3f * Mathf.Sin(angle * 1.7f), Mathf.Sin(angle)) * radius;
            FlyTo(spot, 0.5f, deltaTime);
        }

        [Server]
        public void ServerShowWork(bool isWorking, Vector3 point) {
            _isWorking = isWorking;
            _workPoint = point;
        }

        [Server]
        public void ServerShowCargo(bool isCarrying) =>
            _isCarrying = isCarrying;

        private void Steer(Vector3 wanted, float deltaTime) {
            _velocity = Vector3.Lerp(_velocity, wanted, 1f - Mathf.Exp(-_steering * deltaTime));
            transform.position += _velocity * deltaTime;
            Vector3 facing = _isWorking ? _workPoint - transform.position : _velocity;
            if (facing.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(facing),
                    1f - Mathf.Exp(-6f * deltaTime));
        }

        private void LateUpdate() {
            if (_beam != null) {
                _beam.enabled = _isWorking;
                if (_isWorking) {
                    _beam.SetPosition(0, _beam.transform.position);
                    _beam.SetPosition(1, _workPoint);
                }
            }

            if (_cargo != null && _cargo.activeSelf != _isCarrying)
                _cargo.SetActive(_isCarrying);
            if (_spinner != null && _isWorking)
                _spinner.Rotate(0f, 0f, 720f * Time.deltaTime, Space.Self);
        }
    }
}
