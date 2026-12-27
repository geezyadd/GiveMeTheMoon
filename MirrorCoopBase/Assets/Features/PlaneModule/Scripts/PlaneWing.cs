using UnityEngine;

namespace Features.PlaneModule {
    // One wing of the plane. Broken off, it tumbles away weightless with the rocket under it and dissolves after a while; it is
    // only seen, every peer has its own.
    public sealed class PlaneWing : MonoBehaviour {
        [SerializeField] private MeshFilter _mesh;
        [Tooltip("Stays on the plane and goes off with the wing.")]
        [SerializeField] private Collider _collider;
        [Tooltip("The rocket hanging under it.")]
        [SerializeField] private Transform _rocket;

        private PlaneDebrisMotion _motion;
        private PlaneDissolveSettings _settings;
        private PlaneDissolve _dissolve;
        private float _secondsLeft;

        public Collider Collider => _collider;
        public Transform Rocket => _rocket;
        public bool IsLost { get; private set; }

        private Vector3 Center => transform.TransformPoint(_mesh.sharedMesh.bounds.center);

        public void BreakOff(PlaneDebrisMotion motion, float seconds, PlaneDissolveSettings dissolve) {
            IsLost = true;
            _collider.enabled = false;
            _motion = motion;
            _rocket.SetParent(transform, true);
            transform.SetParent(null, true);
            _settings = dissolve;
            _secondsLeft = seconds;
        }

        private void Update() {
            if (IsLost == false)
                return;

            float deltaTime = Time.deltaTime;
            transform.RotateAround(Center, _motion.Tumble, _motion.Tumble.magnitude * deltaTime);
            transform.position += _motion.Step(Center, deltaTime);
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
