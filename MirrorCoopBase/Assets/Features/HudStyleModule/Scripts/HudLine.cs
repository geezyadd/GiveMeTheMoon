using UnityEngine;
using UnityEngine.UI;

namespace Features.HudStyleModule {
    // A thin line that fills from the left, drawn like the ship's bar: a dim track, the fill and its soft glow, all of
    // one colour.
    public sealed class HudLine : MonoBehaviour {
        [SerializeField] private Image _track;
        [SerializeField] private Image _fill;
        [SerializeField] private Image _glow;
        [SerializeField, Range(0f, 1f)] private float _trackAlpha = 0.35f;
        [SerializeField, Range(0f, 1f)] private float _glowAlpha = 0.35f;

        public void SetColor(Color color) {
            _track.color = WithAlpha(color, _trackAlpha);
            _fill.color = color;
            _glow.color = WithAlpha(color, _glowAlpha);
        }

        public void SetShare(float share) {
            float end = Mathf.Clamp01(share);
            _fill.rectTransform.anchorMax = new Vector2(end, 1f);
            _fill.gameObject.SetActive(end > 0f);
        }

        private static Color WithAlpha(Color color, float alpha) {
            color.a *= alpha;
            return color;
        }
    }
}
