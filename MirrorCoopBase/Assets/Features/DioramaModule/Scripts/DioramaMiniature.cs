using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.DioramaModule {
    // The toy look (tilt-shift): what is far behind or in front of the focus is blurred, and the colours are the dioramas'
    // own. The full strength is what the profiles say; the profiles' assets are never written to.
    public sealed class DioramaMiniature : MonoBehaviour {
        // Millimetres; the shortest lens the depth of field takes blurs nothing that can be seen.
        private const float SHARP_FOCAL_LENGTH = 1f;
        private const float NEAREST_FOCUS = 0.1f;
        private const float WIDEST_APERTURE = 0.01f;

        [Tooltip("A global volume with a Bokeh depth of field.")]
        [SerializeField] private Volume _volume;
        [Tooltip("A global volume with the colours, the same profile for every diorama.")]
        [SerializeField] private Volume _grade;
        [Tooltip("Widens the aperture. A lens blurs far things less, so a scene bigger than a toy needs more than 1; a bigger number = a stronger blur.")]
        [SerializeField, Min(1f)] private float _worldScale = 1f;

        private VolumeProfile _profile;
        private DepthOfField _depthOfField;
        private float _focalLength;

        private void Awake() {
            _profile = _volume.profile;
            if (_profile.TryGet(out _depthOfField) == false)
                throw new InvalidOperationException($"The profile of {_volume.name} lacks a depth of field.");

            _focalLength = _depthOfField.focalLength.value;
            // The profile stops at 1, narrower than a big world needs.
            _depthOfField.aperture.min = WIDEST_APERTURE;
            _depthOfField.aperture.value /= _worldScale;
            Hide();
        }

        private void OnDestroy() =>
            Destroy(_profile);

        // Strength from 0 to 1; the focus is a depth in front of the camera, metres.
        public void Show(float strength, float focusDepth) {
            _depthOfField.focusDistance.value = Mathf.Max(NEAREST_FOCUS, focusDepth);
            _depthOfField.focalLength.value = Mathf.Lerp(SHARP_FOCAL_LENGTH, _focalLength, strength);
            _grade.weight = strength;
            _volume.enabled = true;
            _grade.enabled = true;
        }

        public void Hide() {
            _volume.enabled = false;
            _grade.enabled = false;
        }
    }
}
