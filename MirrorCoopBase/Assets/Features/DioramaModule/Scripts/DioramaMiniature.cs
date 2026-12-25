using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.DioramaModule {
    // The toy look (tilt-shift): a very shallow depth of field, so only a narrow band is sharp, and stronger colours. The
    // full strength is what the profile says; the profile's asset is never written to.
    public sealed class DioramaMiniature : MonoBehaviour {
        // Millimetres; the shortest lens the depth of field takes blurs nothing that can be seen.
        private const float SHARP_FOCAL_LENGTH = 1f;
        private const float NEAREST_FOCUS = 0.1f;

        [Tooltip("A global volume with a Bokeh depth of field and colour adjustments.")]
        [SerializeField] private Volume _volume;

        private VolumeProfile _profile;
        private DepthOfField _depthOfField;
        private ColorAdjustments _colors;
        private float _focalLength;
        private float _saturation;
        private float _contrast;

        private void Awake() {
            _profile = _volume.profile;
            if (_profile.TryGet(out _depthOfField) == false || _profile.TryGet(out _colors) == false)
                throw new InvalidOperationException($"The profile of {_volume.name} lacks an override.");

            _focalLength = _depthOfField.focalLength.value;
            _saturation = _colors.saturation.value;
            _contrast = _colors.contrast.value;
            Hide();
        }

        private void OnDestroy() =>
            Destroy(_profile);

        // Strength from 0 to 1; the focus is a depth in front of the camera, metres.
        public void Show(float strength, float focusDepth) {
            _depthOfField.focusDistance.value = Mathf.Max(NEAREST_FOCUS, focusDepth);
            _depthOfField.focalLength.value = Mathf.Lerp(SHARP_FOCAL_LENGTH, _focalLength, strength);
            _colors.saturation.value = _saturation * strength;
            _colors.contrast.value = _contrast * strength;
            _volume.enabled = true;
        }

        public void Hide() =>
            _volume.enabled = false;
    }
}
