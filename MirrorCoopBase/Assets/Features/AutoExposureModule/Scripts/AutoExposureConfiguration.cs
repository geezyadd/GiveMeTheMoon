using UnityEngine;

namespace Features.AutoExposureModule {
    // How the view gets used to the light: a picture brighter than the usual one is darkened, a darker one is lightened.
    [CreateAssetMenu(fileName = nameof(AutoExposureConfiguration) + "_Default", menuName = "Configurations/AutoExposure/" + nameof(AutoExposureConfiguration))]
    public sealed class AutoExposureConfiguration : ScriptableObject {
        [SerializeField] private Shader _shader;

        [Tooltip("The mean brightness of the picture that is left as it is, in stops (log2 of the linear brightness before tonemapping).")]
        [SerializeField] private float _usualStops = -4f;
        [Tooltip("How much of the difference from the usual brightness is taken away: 0 nothing, 1 all of it.")]
        [Range(0f, 1f)]
        [SerializeField] private float _strength = 0.5f;

        [Header("Limits, stops (1 stop is twice the brightness)")]
        [Range(0f, 3f)]
        [SerializeField] private float _mostDarkened = 0.8f;
        [Range(0f, 3f)]
        [SerializeField] private float _mostLightened = 0.6f;
        [Tooltip("A point counts as no darker and no brighter than this far from the usual brightness, so a laser or a crystal cannot pull the whole picture.")]
        [Range(1f, 8f)]
        [SerializeField] private float _countedRange = 3f;

        [Header("Speed, a share per second")]
        [Tooltip("Getting used to the light.")]
        [SerializeField] private float _darkenSpeed = 2f;
        [Tooltip("Getting used to the dark; an eye is slower at it.")]
        [SerializeField] private float _lightenSpeed = 1f;

        public Shader Shader => _shader;
        public float UsualStops => _usualStops;
        public float Strength => _strength;
        public float MostDarkened => _mostDarkened;
        public float MostLightened => _mostLightened;
        public float CountedRange => _countedRange;
        public float DarkenSpeed => _darkenSpeed;
        public float LightenSpeed => _lightenSpeed;
    }
}
