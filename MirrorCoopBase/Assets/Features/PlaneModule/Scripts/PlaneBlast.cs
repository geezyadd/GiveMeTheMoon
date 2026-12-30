using UnityEngine;

namespace Features.PlaneModule {
    // The fire and the smoke of a plane that has blown up. They fly on where it flew, slower and slower.
    public sealed class PlaneBlast : MonoBehaviour {
        [SerializeField] private ParticleSystem _particles;

        private ParticleSystem[] _systems;
        private PlaneDebrisMotion _motion;
        private PlaneBurstPace _pace;

        public void Go(Vector3 planeVelocity, PlaneBurstSettings settings, LayerMask solid) {
            _systems = GetComponentsInChildren<ParticleSystem>();
            _motion = new PlaneDebrisMotion(planeVelocity * settings.BlastSpeedShare, Vector3.zero, settings.BlastSlowDown, solid);
            _pace = new PlaneBurstPace(settings);
            KeepPace();
            _particles.Play(true);
        }

        private void Update() {
            if (_motion == null)
                return;

            _pace.Step(Time.deltaTime);
            KeepPace();
            transform.position += _motion.Step(transform.position, Time.deltaTime * _pace.Share);
            if (_particles.IsAlive(true) == false)
                Destroy(gameObject);
        }

        private void KeepPace() {
            foreach (ParticleSystem system in _systems) {
                ParticleSystem.MainModule main = system.main;
                main.simulationSpeed = _pace.Share;
            }
        }
    }
}
