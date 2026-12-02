using UnityEngine;

namespace Features.VoiceModule.Effects {
    // A voice effect as data: an FMOD parameter of the voice events. What it does to the voice (pitch, reverb, a radio
    // filter) is drawn in FMOD Studio; a new effect is a parameter there and an asset here.
    [CreateAssetMenu(fileName = "VoiceEffect", menuName = "Audio/Voice Effect")]
    public sealed class VoiceEffect : ScriptableObject {
        [Tooltip("The parameter's name in FMOD Studio, the same in the 3D and the 2D voice event.")]
        [SerializeField] private string _parameterName;
        [Tooltip("The parameter's value that leaves the voice unchanged.")]
        [SerializeField] private float _neutralValue;

        public string ParameterName => _parameterName;
        public float NeutralValue => _neutralValue;
    }
}
