using UnityEngine;
using UnityEngine.UI;

namespace Features.GrappleModule.UI {
    // In reach, the ring of the tool in hand closes in on the crosshair's dot and four arcs come in around it; out of reach
    // the crosshair is as it always was. The ring keeps its own colour: it tells whether the tool is ready.
    public sealed class GrappleReachMarkView : GrappleReachMarkViewBase {
        [Tooltip("The ring of the tool in hand: it closes in.")]
        [SerializeField] private RectTransform _ring;
        [Tooltip("The same ring's opacity: the arcs give way with it to the drill's weak spot mark.")]
        [SerializeField] private CanvasGroup _ringGroup;
        [SerializeField] private Image _arcs;
        [Tooltip("The ring's size in reach, a share of its own.")]
        [SerializeField, Range(0.3f, 1f)] private float _ringScale = 0.62f;
        [Tooltip("How far out the arcs start, a share of their size.")]
        [SerializeField, Min(1f)] private float _arcsStartScale = 1.5f;
        [Tooltip("How long the mark takes to come and to go, seconds.")]
        [SerializeField, Min(0.01f)] private float _seconds = 0.12f;

        private bool _isInReach;
        private float _shown;

        public override void SetInReach(bool isInReach) =>
            _isInReach = isInReach;

        private void Update() {
            _shown = Mathf.MoveTowards(_shown, _isInReach ? 1f : 0f, Time.unscaledDeltaTime / _seconds);
            float eased = Mathf.SmoothStep(0f, 1f, _shown);
            _ring.localScale = ScaleOf(Mathf.Lerp(1f, _ringScale, eased));

            float alpha = eased * _ringGroup.alpha;
            _arcs.enabled = alpha > 0.004f;
            if (_arcs.enabled == false)
                return;

            Color color = _arcs.color;
            color.a = alpha;
            _arcs.color = color;
            _arcs.rectTransform.localScale = ScaleOf(Mathf.Lerp(_arcsStartScale, 1f, eased));
        }

        private static Vector3 ScaleOf(float scale) =>
            new(scale, scale, 1f);
    }
}
