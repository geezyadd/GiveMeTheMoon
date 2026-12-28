using UnityEngine;

namespace Features.DroneModule.Look {
    // The flames under a drone's turbines, on every peer: short while it hangs, long at speed. The speed is taken from the
    // body's own movement, so nothing is sent.
    public sealed class DroneThrusters : MonoBehaviour {
        [Tooltip("The flames; each is as long as its local scale's Y, metres.")]
        [SerializeField] private Transform[] _flames;
        [Tooltip("How long a flame is while the drone hangs and at full speed, metres.")]
        [SerializeField] private Vector2 _length = new(0.22f, 0.75f);
        [Tooltip("The speed of the longest flame, m/s.")]
        [SerializeField, Min(0.1f)] private float _fullSpeed = 14f;
        [Tooltip("How much of its length a flame flickers by.")]
        [SerializeField, Range(0f, 1f)] private float _flicker = 0.25f;
        [Tooltip("Flickers per second.")]
        [SerializeField, Min(0f)] private float _flickerRate = 14f;
        [Tooltip("How fast the flames follow the speed, per second.")]
        [SerializeField, Min(0.1f)] private float _following = 5f;

        private Vector3 _lastPosition;
        private float _thrust;

        private void OnEnable() =>
            _lastPosition = transform.position;

        private void LateUpdate() {
            if (Time.deltaTime <= 0f)
                return;

            float speed = (transform.position - _lastPosition).magnitude / Time.deltaTime;
            _lastPosition = transform.position;
            _thrust = Mathf.Lerp(_thrust, Mathf.Clamp01(speed / _fullSpeed), 1f - Mathf.Exp(-_following * Time.deltaTime));
            float length = Mathf.Lerp(_length.x, _length.y, _thrust);
            for (int i = 0; i < _flames.Length; i++) {
                float noise = Mathf.PerlinNoise(Time.time * _flickerRate, i * 7.3f) * 2f - 1f;
                Vector3 scale = _flames[i].localScale;
                scale.y = length * (1f + _flicker * noise);
                _flames[i].localScale = scale;
            }
        }
    }
}
