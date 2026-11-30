using UnityEngine;

namespace Features.TelescopeModule.Views {
    // A telescope's moving parts: the tube turns on its legs, and the eye looks along it.
    public sealed class TelescopeMount : MonoBehaviour {
        [Tooltip("Turns the tube left and right on the legs.")]
        [SerializeField] private Transform _yawPivot;
        [Tooltip("Tilts the tube, inside the yaw pivot; its forward is where the tube points.")]
        [SerializeField] private Transform _pitchPivot;
        [Tooltip("The view through the telescope, inside the pitch pivot and looking along it.")]
        [SerializeField] private Transform _eye;
        [Tooltip("Where the observer stands, behind the tube and facing along it, at the legs' height; inside the yaw pivot, so it turns with the tube.")]
        [SerializeField] private Transform _seatPoint;

        public Transform Eye => _eye;
        public Transform SeatPoint => _seatPoint;

        public void Show(float yaw, float pitch) {
            _yawPivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
            _pitchPivot.localRotation = Quaternion.Euler(-pitch, 0f, 0f);
        }

        // A world direction in the frame the yaw and pitch are in.
        public Vector3 ToMount(Vector3 worldDirection) =>
            _yawPivot.parent.InverseTransformDirection(worldDirection);
    }
}
