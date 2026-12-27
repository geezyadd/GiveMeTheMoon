using UnityEngine;

namespace Features.PlaneModule {
    // The smoke out of a torn place: it trails behind whatever it hangs on. The particle system destroys itself once
    // stopped and empty (its Stop Action).
    public sealed class PlaneSmoke : MonoBehaviour {
        [SerializeField] private ParticleSystem _particles;

        private float _size;
        private float _rate;

        private void Awake() {
            _size = _particles.main.startSizeMultiplier;
            _rate = _particles.emission.rateOverDistanceMultiplier;
        }

        public void Begin() =>
            _particles.Play();

        // Thinner than the prefab's own, 0 to 1.
        public void Begin(float strength) {
            ParticleSystem.MainModule main = _particles.main;
            ParticleSystem.EmissionModule emission = _particles.emission;
            main.startSizeMultiplier = _size * strength;
            // Smaller puffs stand closer, so that the trail does not fall apart.
            emission.rateOverDistanceMultiplier = _rate / Mathf.Max(0.3f, strength);
            if (_particles.isPlaying == false)
                _particles.Play();
        }

        // What it hangs on goes away: the smoke already in the air stays and thins out by itself.
        public void LetGo() {
            // Let go before, it may have thinned out and gone by now.
            if (_particles == null || _particles.isPlaying == false)
                return;

            transform.SetParent(null, true);
            _particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
