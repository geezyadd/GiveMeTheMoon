using Features.DioramaModule.Level;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The claw as something that holds a runner: a floor that carries them like a moving platform, with walls round it.
    // Solid only while a runner is in it.
    public sealed class DioramaClawGrip : MonoBehaviour {
        [SerializeField] private DioramaPlatform _platform;
        [Tooltip("The floor and the walls.")]
        [SerializeField] private Collider[] _solids;

        public void Place(Vector3 position, Quaternion rotation) =>
            _platform.Place(position, rotation);

        // Once every physics step.
        public void Step(Vector3 position, Quaternion rotation, bool isSolid) {
            foreach (Collider solid in _solids)
                solid.enabled = isSolid;
            _platform.Move(position, rotation);
        }

        public bool Holds(Vector3 worldPoint) =>
            _platform.Holds(worldPoint);
    }
}
