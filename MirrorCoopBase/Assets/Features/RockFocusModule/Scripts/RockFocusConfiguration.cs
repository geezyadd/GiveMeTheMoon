using UnityEngine;
using UnityEngine.Rendering;

namespace Features.RockFocusModule {
    // How the view focuses on the rock the player drills.
    [CreateAssetMenu(fileName = nameof(RockFocusConfiguration) + "_Default", menuName = "Configurations/RockFocus/" + nameof(RockFocusConfiguration))]
    public sealed class RockFocusConfiguration : ScriptableObject {
        [Tooltip("A global volume with a Depth Of Field override in the Gaussian mode; its Max Radius is how strong the blur is (near 1.5 small bright things turn into squares).")]
        [SerializeField] private Volume _volumePrefab;

        [Tooltip("The blur starts no nearer to the camera than this, metres.")]
        [SerializeField] private float _nearestStart = 12.79f;
        [Tooltip("On a big rock the blur starts this far behind its far side, metres.")]
        [SerializeField] private float _sharpBehind = 2f;
        [Tooltip("From where the blur starts to where it is full, metres.")]
        [SerializeField] private float _blurRange = 17f;

        [Header("Time, seconds")]
        [Tooltip("How long the blur takes to come once the drill bites.")]
        [SerializeField] private float _focusSeconds = 0.6f;
        [Tooltip("The player still counts as drilling this long after the last bite, so a short miss does not flicker the blur.")]
        [SerializeField] private float _keepSeconds = 0.5f;
        [Tooltip("How long the blur takes to go away after the drilling.")]
        [SerializeField] private float _releaseSeconds = 1.2f;

        public Volume VolumePrefab => _volumePrefab;
        public float NearestStart => _nearestStart;
        public float SharpBehind => _sharpBehind;
        public float BlurRange => _blurRange;
        public float FocusSeconds => _focusSeconds;
        public float KeepSeconds => _keepSeconds;
        public float ReleaseSeconds => _releaseSeconds;
    }
}
