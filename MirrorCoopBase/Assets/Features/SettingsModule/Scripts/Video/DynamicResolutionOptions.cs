using System;
using UnityEngine;

namespace Features.SettingsModule.Video {
    // How dynamic resolution lowers the render scale while the video card is late.
    [Serializable]
    public sealed class DynamicResolutionOptions {
        [Tooltip("The frame rate it holds. A lower FPS limit of the player is held instead; a higher one is not worth a blurred picture.")]
        [SerializeField, Min(20f)] private float _targetFrameRate = 60f;
        [Tooltip("The lowest render scale it goes to, a share of the screen.")]
        [SerializeField, Range(0.3f, 1f)] private float _minScale = 0.6f;
        [SerializeField, Range(0.01f, 0.25f)] private float _step = 0.05f;
        [Tooltip("It lowers while the video card takes more than this share of the frame's time.")]
        [SerializeField, Range(0.5f, 1f)] private float _lowerAbove = 0.95f;
        [Tooltip("It raises when the next step up would still take less than this share of the frame's time.")]
        [SerializeField, Range(0.3f, 1f)] private float _raiseBelow = 0.8f;
        [Tooltip("Seconds over the limit before it lowers.")]
        [SerializeField, Min(0.05f)] private float _lowerSeconds = 0.3f;
        [Tooltip("Seconds with time to spare before it raises by one step.")]
        [SerializeField, Min(0.05f)] private float _raiseSeconds = 1.5f;

        public float TargetFrameRate => _targetFrameRate;
        public float MinScale => _minScale;
        public float Step => _step;
        public float LowerAbove => _lowerAbove;
        public float RaiseBelow => _raiseBelow;
        public float LowerSeconds => _lowerSeconds;
        public float RaiseSeconds => _raiseSeconds;
    }
}
