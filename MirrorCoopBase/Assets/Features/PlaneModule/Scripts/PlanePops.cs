using UnityEngine;

namespace Features.PlaneModule {
    // Small bursts along the fuselage, one after another, right before the plane blows up by itself: empty, or without a wing.
    public sealed class PlanePops : MonoBehaviour {
        [Tooltip("They go off in this order.")]
        [SerializeField] private ParticleSystem[] _pops;
        [Tooltip("The first one is this long before the explosion, seconds.")]
        [SerializeField, Min(0f)] private float _firstSeconds = 0.9f;
        [Tooltip("The last one is this long before it, seconds.")]
        [SerializeField, Min(0f)] private float _lastSeconds = 0.2f;

        private int _next;

        // Every frame while the plane's time runs out.
        public void Step(float secondsLeft) {
            while (_next < _pops.Length && secondsLeft <= SecondsOf(_next))
                _pops[_next++].Play(true);
        }

        private float SecondsOf(int pop) =>
            _pops.Length < 2 ? _firstSeconds : Mathf.Lerp(_firstSeconds, _lastSeconds, pop / (_pops.Length - 1f));
    }
}
