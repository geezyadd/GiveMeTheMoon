using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // Spins the propellers around the plane's forward axis.
    public sealed class PlanePropellers : MonoBehaviour {
        [Tooltip("Of all levels of detail.")]
        [SerializeField] private Transform[] _propellers;
        [SerializeField] private float _degreesPerSecond = 1400f;

        private void Update() {
            foreach (Transform propeller in _propellers)
                propeller.Rotate(transform.forward, _degreesPerSecond * Time.deltaTime, Space.World);
        }
    }
}
