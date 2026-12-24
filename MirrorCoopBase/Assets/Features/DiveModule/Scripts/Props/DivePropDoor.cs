using UnityEngine;

namespace Features.DiveModule.Props {
    // A door that dangles on its hinge, on every peer by itself: nothing of it is sent. The swinging is done by an unseen
    // body on a real hinge joint; it leaves the prop's hierarchy, or the prop's own moves would carry it along. The door that is
    // seen stays on the prop and only takes the hinge's angle, so it never comes off its hinges, also on a client,
    // where the network moves the prop. The swinging body has no collider: ropes, shots and players meet the prop's own.
    public sealed class DivePropDoor : MonoBehaviour {
        [Tooltip("The door that is seen; its pivot is on the hinges.")]
        [SerializeField] private Transform _door;
        [Tooltip("The unseen body that swings, at the door's place, its joint connected to the prop. Off in the prefab: the " +
            "joint takes the prop's size when it is switched on.")]
        [SerializeField] private HingeJoint _hinge;
        [SerializeField] private Rigidbody _swinging;
        [Tooltip("The door from its hinges, in the swinging body's own space: a box, for its weight.")]
        [SerializeField] private Bounds _shape;
        [Tooltip("The hinges' line, in the door's own space.")]
        [SerializeField] private Vector3 _axis = Vector3.up;
        [Tooltip("The door gets a push of up to this when the prop appears, degrees a second.")]
        [SerializeField, Min(0f)] private float _mostStartPush = 60f;

        [Tooltip("The door dangles while the camera is this near, metres; farther off it is shut and costs no physics.")]
        [SerializeField, Min(0f)] private float _swingDistance = 50f;

        private Quaternion _closed;
        private Vector3 _swingingPosition;
        private Quaternion _swingingRotation;
        private Camera _camera;

        private void Start() {
            _closed = _door.localRotation;
            _swingingPosition = transform.InverseTransformPoint(_swinging.transform.position);
            _swingingRotation = Quaternion.Inverse(transform.rotation) * _swinging.transform.rotation;
            _swinging.transform.SetParent(null, true);
        }

        // The joint counts its angle from the pose it is switched on in, so the door always starts shut.
        private void StartSwinging() {
            _swinging.transform.SetPositionAndRotation(transform.TransformPoint(_swingingPosition),
                transform.rotation * _swingingRotation);
            SetWeight();
            _swinging.gameObject.SetActive(true);
            float push = Random.Range(0f, _mostStartPush) * Mathf.Deg2Rad * Mathf.Sign(_hinge.limits.max + _hinge.limits.min);
            _swinging.angularVelocity = _swinging.transform.TransformDirection(_hinge.axis) * push;
        }

        // No collider tells the physics where the door's weight is.
        private void SetWeight() {
            float scale = _swinging.transform.lossyScale.x;
            Vector3 size = _shape.size * scale;
            Vector3 squares = Vector3.Scale(size, size);
            _swinging.centerOfMass = _shape.center * scale;
            _swinging.inertiaTensor = new Vector3(squares.y + squares.z, squares.x + squares.z, squares.x + squares.y)
                * (_swinging.mass / 12f);
            _swinging.inertiaTensorRotation = Quaternion.identity;
        }

        private void StopSwinging() {
            _swinging.gameObject.SetActive(false);
            _door.localRotation = _closed;
        }

        private bool IsCameraNear() {
            if (_camera == null)
                _camera = Camera.main;
            return _camera != null
                && (_camera.transform.position - transform.position).sqrMagnitude <= _swingDistance * _swingDistance;
        }

        private void LateUpdate() {
            bool isNear = IsCameraNear();
            if (isNear != _swinging.gameObject.activeSelf) {
                if (isNear)
                    StartSwinging();
                else
                    StopSwinging();
            }
            if (isNear == false)
                return;

            float angle = _hinge.angle;
            // The joint has no angle before the first physics step.
            if (float.IsNaN(angle) == false)
                _door.localRotation = _closed * Quaternion.AngleAxis(angle, _axis);
        }

        private void OnDestroy() {
            if (_swinging != null)
                Destroy(_swinging.gameObject);
        }
    }
}
