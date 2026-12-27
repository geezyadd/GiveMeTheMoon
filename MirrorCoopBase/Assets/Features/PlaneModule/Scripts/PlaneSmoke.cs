using UnityEngine;

namespace Features.PlaneModule {
    // The smoke out of a torn place: it trails behind whatever it hangs on. The particle system destroys itself once
    // stopped and empty (its Stop Action).
    public sealed class PlaneSmoke : MonoBehaviour {
        [SerializeField] private ParticleSystem _particles;

        public void Begin() =>
            _particles.Play();

        // What it hangs on goes away: the smoke already in the air stays and thins out by itself.
        public void LetGo() {
            if (_particles.isPlaying == false)
                return;

            transform.SetParent(null, true);
            _particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
