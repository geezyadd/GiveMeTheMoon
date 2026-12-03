using System;
using UnityEngine;

namespace Features.VoiceModule.Distance {
    // One FMOD parameter of the 3D voice event driven by the distance to the listener: its name and its curve.
    [Serializable]
    public sealed class VoiceDistanceParameter {
        [Tooltip("The parameter's name in FMOD Studio: local (not global), 0 to 1, in the 3D voice event. Empty: not set.")]
        [SerializeField] private string _parameterName;
        [Tooltip("The parameter's value (Y, 0 to 1) by the share of the max distance (X, 0 to 1: 0 at the listener, 1 at the max distance).")]
        [SerializeField] private AnimationCurve _normalizedCurve;

        public VoiceDistanceParameter() :
            this(string.Empty, new AnimationCurve()) {
        }

        public VoiceDistanceParameter(string parameterName, AnimationCurve normalizedCurve) {
            _parameterName = parameterName;
            _normalizedCurve = normalizedCurve;
        }

        public string ParameterName => _parameterName;

        public bool IsSet =>
            string.IsNullOrEmpty(_parameterName) == false;

        // share: the distance as a share of the max distance, 0 to 1.
        public float Evaluate(float share) =>
            _normalizedCurve == null ? 0f : Mathf.Clamp01(_normalizedCurve.Evaluate(Mathf.Clamp01(share)));
    }
}
