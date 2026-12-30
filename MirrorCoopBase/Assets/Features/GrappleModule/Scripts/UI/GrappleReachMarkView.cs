using UnityEngine;

namespace Features.GrappleModule.UI {
    // Four very short arcs always stand around the ring of the tool in hand. In reach each opens to both sides into a full
    // arc and shuts again out of reach, always at the same thickness. A press that hooks makes them flash and jump out a
    // little. The ring itself is never touched: it tells whether the tool is ready.
    public sealed class GrappleReachMarkView : GrappleReachMarkViewBase {
        [Tooltip("The opacity of the ring of the tool in hand: the arcs give way with it to the drill's weak spot mark.")]
        [SerializeField] private CanvasGroup _ringGroup;
        [SerializeField] private GrappleReachArcsGraphic _arcs;

        [Header("In reach")]
        [Tooltip("How far a shut arc reaches to each side of its middle, degrees.")]
        [SerializeField, Range(0f, 45f)] private float _shutHalfDegrees = 5f;
        [SerializeField, Range(0f, 45f)] private float _openHalfDegrees = 24f;
        [SerializeField, Range(0f, 1f)] private float _shutOpacity = 0.55f;
        [SerializeField, Min(0.001f)] private float _openSeconds = 0.13f;
        [SerializeField, Min(0.001f)] private float _shutSeconds = 0.11f;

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
        private float _openness;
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
            // The rock just hooked is no target any more, but the arcs stay open until the flash is over.
            bool isOpen = _isInReach || _sinceHook < _flashHoldSeconds + _flashFadeSeconds;
            _openness = Mathf.MoveTowards(_openness, isOpen ? 1f : 0f, Time.unscaledDeltaTime / (isOpen ? _openSeconds : _shutSeconds));
            float open = Mathf.SmoothStep(0f, 1f, _openness);
            _offset = OffsetAt(_sinceHook);
            float flash = 1f - Mathf.Clamp01((_sinceHook - _flashHoldSeconds) / _flashFadeSeconds);

            Color color = Color.Lerp(_color, _flashColor, flash);
            color.a = Mathf.Lerp(_shutOpacity, 1f, open) * _ringGroup.alpha;
            _arcs.color = color;
            _arcs.SetArcs(Mathf.Lerp(_shutHalfDegrees, _openHalfDegrees, open), _offset);
            _sinceHook += Time.unscaledDeltaTime;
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
