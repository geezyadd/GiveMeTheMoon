using UnityEngine;
using UnityEngine.UI;

namespace Features.GrappleModule.UI {
    // In reach, the ring of the tool in hand closes in on the crosshair's dot and four arcs stand around it at once; out of reach
    // the crosshair is as it always was. The ring keeps its own colour: it tells whether the tool is ready.
    public sealed class GrappleReachMarkView : GrappleReachMarkViewBase {
        [Tooltip("The ring of the tool in hand: it closes in.")]
        [SerializeField] private RectTransform _ring;
        [Tooltip("The same ring's opacity: the arcs give way with it to the drill's weak spot mark.")]
        [SerializeField] private CanvasGroup _ringGroup;
        [SerializeField] private Image _arcs;
        [Tooltip("The ring's size in reach, a share of its own.")]
        [SerializeField, Range(0.3f, 1f)] private float _ringScale = 0.62f;
        [Tooltip("The arcs stay this long after the last moment in reach, seconds: they do not flicker at the very end of the rope.")]
        [SerializeField, Min(0f)] private float _arcsHoldSeconds = 0.15f;
        [Tooltip("How long the ring takes to close in and to open, seconds.")]
        [SerializeField, Min(0.01f)] private float _seconds = 0.12f;

        private bool _isInReach;
        private float _shown;
        private float _arcsLeft;

        public override void SetInReach(bool isInReach) =>
            _isInReach = isInReach;

        private void Update() {
            _shown = Mathf.MoveTowards(_shown, _isInReach ? 1f : 0f, Time.unscaledDeltaTime / _seconds);
            float eased = Mathf.SmoothStep(0f, 1f, _shown);
            _ring.localScale = ScaleOf(Mathf.Lerp(1f, _ringScale, eased));

            _arcsLeft = _isInReach ? _arcsHoldSeconds : _arcsLeft - Time.unscaledDeltaTime;
            float alpha = _isInReach || _arcsLeft > 0f ? _ringGroup.alpha : 0f;
            _arcs.enabled = alpha > 0.004f;
            if (_arcs.enabled == false)
                return;

            Color color = _arcs.color;
            color.a = alpha;
            _arcs.color = color;
        }

        private static Vector3 ScaleOf(float scale) =>
            new(scale, scale, 1f);
    }
}
