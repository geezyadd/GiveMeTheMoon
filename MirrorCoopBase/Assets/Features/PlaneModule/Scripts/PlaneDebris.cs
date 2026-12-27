using UnityEngine;

namespace Features.PlaneModule {
    // A piece torn off the plane: it tumbles away weightless and dissolves after a while. It is only seen, every peer has its own.
    public sealed class PlaneDebris : MonoBehaviour {
        [SerializeField] private MeshFilter _mesh;

        private PlaneDebrisMotion _motion;
        private PlaneBurstPace _pace;
        private PlaneDissolveSettings _settings;
        private PlaneDissolve _dissolve;
        private float _secondsLeft;

        public Vector3 Center => transform.TransformPoint(_mesh.sharedMesh.bounds.center);

        // The pace: null for one that was not torn off by an explosion.
        public void Fly(PlaneDebrisMotion motion, PlaneBurstPace pace, float seconds, PlaneDissolveSettings dissolve) {
            _motion = motion;
            _pace = pace;
            _secondsLeft = seconds;
            _settings = dissolve;
            transform.SetParent(null, true);
        }

        private void Update() {
            if (_motion == null)
                return;

            float deltaTime = Time.deltaTime;
            _pace?.Step(deltaTime);
            float shown = deltaTime * (_pace?.Share ?? 1f);
            transform.RotateAround(Center, _motion.Tumble, _motion.Tumble.magnitude * shown);
            transform.position += _motion.Step(Center, shown);
            GoAway(deltaTime);
        }

        private void GoAway(float deltaTime) {
            _secondsLeft -= deltaTime;
            if (_dissolve != null)
                _dissolve.Step(deltaTime);
            else if (_secondsLeft <= _settings.VanishSeconds)
                _dissolve = new PlaneDissolve(transform, _settings, false);

            if (_dissolve != null && _dissolve.IsOver)
                Destroy(gameObject);
        }
    }
}
