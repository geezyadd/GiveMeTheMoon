using System;
using UnityEngine;

namespace Features.MenuSkitModule {
    // How the television answers a hit: it is pushed back, swells and turns away from the touched place, then springs back to rest.
    [Serializable]
    public sealed class TelevisionWobble {
        private const float Step = 1f / 120f;
        private const float LongestFrame = 0.1f;

        [Tooltip("How hard it is pulled back to rest: more is a faster shake.")]
        [SerializeField, Min(0f)] private float _stiffness = 380f;
        [Tooltip("How soon the shake dies out.")]
        [SerializeField, Min(0f)] private float _damping = 9f;
        [Tooltip("How fast it swells at a hit, parts of its size a second.")]
        [SerializeField, Min(0f)] private float _swell = 2.4f;
        [Tooltip("How fast it is pushed away, metres a second.")]
        [SerializeField, Min(0f)] private float _push = 1.4f;
        [Tooltip("How fast it turns away from the touched place, degrees a second for a metre from its middle.")]
        [SerializeField, Min(0f)] private float _turn = 520f;
        [Tooltip("How fast it rolls to one side, degrees a second: a hit in the very middle shakes it too.")]
        [SerializeField, Min(0f)] private float _roll = 110f;

        private float _sizeSpeed;
        private float _backSpeed;
        private Vector3 _turnSpeed;

        // Added to 1.
        public float Size { get; private set; }
        // Metres away from the viewer.
        public float Back { get; private set; }
        public Vector3 Degrees { get; private set; }

        // Point: from the television's middle, x and y along the screen, z out of it. Side: -1 or 1, where it rolls.
        public void Hit(Vector3 point, float side) {
            _sizeSpeed = _swell;
            _backSpeed = _push;
            _turnSpeed = new Vector3(-point.y, point.x, 0f) * _turn + Vector3.forward * (side * _roll);
        }

        public void Advance(float seconds) {
            // By small steps: a long frame would throw the springs out.
            for (float left = Mathf.Min(seconds, LongestFrame); left > 0f; left -= Step) {
                float step = Mathf.Min(left, Step);
                _sizeSpeed -= (Size * _stiffness + _sizeSpeed * _damping) * step;
                Size += _sizeSpeed * step;
                _backSpeed -= (Back * _stiffness + _backSpeed * _damping) * step;
                Back += _backSpeed * step;
                _turnSpeed -= (Degrees * _stiffness + _turnSpeed * _damping) * step;
                Degrees += _turnSpeed * step;
            }
        }
    }
}
