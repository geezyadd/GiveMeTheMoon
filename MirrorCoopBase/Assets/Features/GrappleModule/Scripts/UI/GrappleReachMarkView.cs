using UnityEngine;

namespace Features.GrappleModule.UI {
    // In reach, four arcs stand around the ring of the tool in hand, at once and without an animation; out of reach the
    // crosshair is as it always was. Only a press that hooks makes the arcs flash and jump out a little. The ring itself is
    // never touched: it tells whether the tool is ready.
    public sealed class GrappleReachMarkView : GrappleReachMarkViewBase {
        [Tooltip("The opacity of the ring of the tool in hand: the arcs give way with it to the drill's weak spot mark.")]
        [SerializeField] private CanvasGroup _ringGroup;
        [SerializeField] private GrappleReachArcsGraphic _arcs;
        [Tooltip("The arcs stay this long after the last moment in reach, seconds: they do not flicker at the very end of the rope.")]
        [SerializeField, Min(0f)] private float _arcsHoldSeconds = 0.15f;

        [Header("On a hook")]
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private Color _flashColor = Color.white;
        [SerializeField, Min(0f)] private float _flashHoldSeconds = 0.07f;
        [SerializeField, Min(0.001f)] private float _flashFadeSeconds = 0.23f;
        [Tooltip("How far the arcs jump out, in the canvas's units.")]
        [SerializeField, Min(0f)] private float _pushDistance = 6f;
        [SerializeField, Min(0.001f)] private float _pushOutSeconds = 0.035f;
        [SerializeField, Min(0.001f)] private float _pushBackSeconds = 0.09f;

        private bool _isInReach;
        private float _arcsLeft;
        private float _offset;
        private float _offsetAtHook;
        private float _sinceHook = float.PositiveInfinity;

        public override void SetInReach(bool isInReach) =>
            _isInReach = isInReach;

        // From where the arcs are now: a quick second hook does not make them jump back.
        public override void PlayHooked() {
            _offsetAtHook = _offset;
            _sinceHook = 0f;
        }

        private void Update() {
            _arcsLeft = _isInReach ? _arcsHoldSeconds : _arcsLeft - Time.unscaledDeltaTime;
            // The rock just hooked is no target any more, but the arcs stay until the flash is over.
            bool isFlashing = _sinceHook < _flashHoldSeconds + _flashFadeSeconds;
            float alpha = _isInReach || _arcsLeft > 0f || isFlashing ? _ringGroup.alpha : 0f;
            _offset = OffsetAt(_sinceHook);
            float flash = 1f - Mathf.Clamp01((_sinceHook - _flashHoldSeconds) / _flashFadeSeconds);
            _sinceHook += Time.unscaledDeltaTime;

            _arcs.enabled = alpha > 0.004f;
            if (_arcs.enabled == false)
                return;

            Color color = Color.Lerp(_color, _flashColor, flash);
            color.a = alpha;
            _arcs.color = color;
            _arcs.SetOffset(_offset);
        }

        private float OffsetAt(float sinceHook) {
            if (sinceHook < _pushOutSeconds) {
                float left = 1f - sinceHook / _pushOutSeconds;
                return Mathf.Lerp(_pushDistance, _offsetAtHook, left * left);
            }

            float back = 1f - Mathf.Clamp01((sinceHook - _pushOutSeconds) / _pushBackSeconds);
            return _pushDistance * back * back;
        }
    }
}
