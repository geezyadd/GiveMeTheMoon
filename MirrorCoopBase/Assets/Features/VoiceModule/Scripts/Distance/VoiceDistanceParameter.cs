using System;
using UnityEngine;

namespace Features.VoiceModule.Distance {
    // One FMOD parameter of the 3D voice event driven by the distance to the listener: its name and its curve.
    [Serializable]
    public sealed class VoiceDistanceParameter {
        [Tooltip("The parameter's name in FMOD Studio: local (not global), 0 to 1, in the 3D voice event. Empty: not set.")]
        [SerializeField] private string _parameterName;
        [Tooltip("The parameter's value (Y, 0 to 1) by the distance from the listener to the speaker's mouth (X, metres).")]
        [SerializeField] private AnimationCurve _curve;

        public VoiceDistanceParameter() :
            this(string.Empty, new AnimationCurve()) {
        }

        public VoiceDistanceParameter(string parameterName, AnimationCurve curve) {
            _parameterName = parameterName;
            _curve = curve;
        }

        public string ParameterName => _parameterName;

        public bool IsSet =>
            string.IsNullOrEmpty(_parameterName) == false;

        public float Evaluate(float distance) =>
            _curve == null ? 0f : Mathf.Clamp01(_curve.Evaluate(distance));
    }
}
