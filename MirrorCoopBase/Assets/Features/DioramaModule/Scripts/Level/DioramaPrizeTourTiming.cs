using System;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // When the camera of a tour is where: 0 at the level's own view, 1 before the prize.
    [Serializable]
    public sealed class DioramaPrizeTourTiming {
        [Tooltip("The whole level is seen first; the black screen opens meanwhile.")]
        [SerializeField, Min(0f)] private float _levelSeconds = 1.1f;
        [SerializeField, Min(0.1f)] private float _turnSeconds = 1.8f;
        [SerializeField, Min(0f)] private float _prizeSeconds = 1.3f;

        public float WholeSeconds => _levelSeconds + _turnSeconds + _prizeSeconds + _turnSeconds;

        public float GetWeight(float seconds) {
            float turned = Mathf.Min(seconds - _levelSeconds, WholeSeconds - seconds);
            return Mathf.SmoothStep(0f, 1f, turned / _turnSeconds);
        }
    }
}
