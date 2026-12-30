using UnityEngine;
using UnityEngine.UI;

namespace Features.GrappleModule.UI {
    // In reach, four arcs stand around the ring of the tool in hand, at once and without an animation; out of reach the
    // crosshair is as it always was. The ring itself is never touched: it tells whether the tool is ready.
    public sealed class GrappleReachMarkView : GrappleReachMarkViewBase {
        [Tooltip("The opacity of the ring of the tool in hand: the arcs give way with it to the drill's weak spot mark.")]
        [SerializeField] private CanvasGroup _ringGroup;
        [SerializeField] private Image _arcs;
        [Tooltip("The arcs stay this long after the last moment in reach, seconds: they do not flicker at the very end of the rope.")]
        [SerializeField, Min(0f)] private float _arcsHoldSeconds = 0.15f;

        private bool _isInReach;
        private float _arcsLeft;

        public override void SetInReach(bool isInReach) =>
            _isInReach = isInReach;

        private void Update() {
            _arcsLeft = _isInReach ? _arcsHoldSeconds : _arcsLeft - Time.unscaledDeltaTime;
            float alpha = _isInReach || _arcsLeft > 0f ? _ringGroup.alpha : 0f;
            _arcs.enabled = alpha > 0.004f;
            if (_arcs.enabled == false)
                return;

            Color color = _arcs.color;
            color.a = alpha;
            _arcs.color = color;
        }
    }
}
