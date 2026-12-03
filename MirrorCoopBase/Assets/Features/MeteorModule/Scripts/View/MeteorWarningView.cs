using UnityEngine;

namespace Features.MeteorModule.Scripts.View {
    // The warning a shower gives from its side of the sky before and while its meteors come: a glow and streaks,
    // turned to face the ship. Pooled: off while no shower is coming.
    public sealed class MeteorWarningView : MonoBehaviour {
        [SerializeField] private ParticleSystem[] _particles = System.Array.Empty<ParticleSystem>();

        public void Show(Vector3 position, Vector3 lookAt) {
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookAt - position));
            if (gameObject.activeSelf)
                return;

            gameObject.SetActive(true);
            foreach (ParticleSystem particle in _particles)
                particle.Play(true);
        }

        public void Hide() {
            foreach (ParticleSystem particle in _particles)
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            gameObject.SetActive(false);
        }
    }
}
