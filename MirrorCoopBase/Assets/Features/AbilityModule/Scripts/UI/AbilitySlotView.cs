using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.AbilityModule.UI {
    // One ability slot, a tile like the shop tree's in the ability's own colour, with its key under it. On cooldown the
    // tile goes dark, fills up again from the bottom and counts the seconds; ready again it jumps and its glow flashes. An
    // empty slot is not shown.
    public sealed class AbilitySlotView : MonoBehaviour {
        [SerializeField] private RectTransform _tile;
        [SerializeField] private Image _glow;
        [Tooltip("The part of the tile that is ready again: a filled image, bottom to top.")]
        [SerializeField] private Image _charge;
        [SerializeField] private Image _border;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _seconds;
        [SerializeField] private TMP_Text _key;
        [Header("Look")]
        [Tooltip("How much of the ability's colour the charged part of the tile takes.")]
        [SerializeField, Range(0f, 1f)] private float _chargeAlpha = 0.35f;
        [SerializeField, Range(0f, 1f)] private float _coolingIconAlpha = 0.12f;
        [Header("Motion")]
        [Tooltip("The jump of the tile when the ability is bought or ready again, a share of its size.")]
        [SerializeField, Min(0f)] private float _readyJump = 0.18f;
        [SerializeField, Min(0.01f)] private float _readyJumpSeconds = 0.35f;
        [Tooltip("Under this many seconds the count shows tenths.")]
        [SerializeField, Min(0f)] private float _tenthsUnderSeconds = 1f;

        private Color _accent = Color.white;
        private bool _hasAbility;
        private bool _isCooling;
        private double _readyAt = double.NegativeInfinity;
        private float _cooldownSeconds;
        private float _jumpLeft;

        public void SetKey(string key) =>
            _key.text = key;

        public void SetAbility(Sprite icon, Color accent) {
            if (_hasAbility == false || _icon.sprite != icon)
                _jumpLeft = 1f;

            _hasAbility = true;
            _accent = accent;
            _icon.sprite = icon;
            _icon.enabled = true;
            _border.color = accent;
            gameObject.SetActive(true);
            Refresh();
        }

        public void SetEmpty() {
            _hasAbility = false;
            _isCooling = false;
            gameObject.SetActive(false);
        }

        public void SetCooldown(double readyAt, float seconds) {
            _readyAt = readyAt;
            _cooldownSeconds = seconds;
            Refresh();
        }

        private void Update() {
            if (_hasAbility)
                Refresh();

            _jumpLeft = Mathf.Max(0f, _jumpLeft - Time.unscaledDeltaTime / _readyJumpSeconds);
            _tile.localScale = Vector3.one * (1f + _readyJump * Mathf.Sin(_jumpLeft * Mathf.PI));
            _glow.color = WithAlpha(_accent, _jumpLeft);
        }

        private void Refresh() {
            float left = Mathf.Max(0f, (float)(_readyAt - Time.timeAsDouble));
            bool isCooling = _hasAbility && left > 0f;
            if (_isCooling && isCooling == false && _hasAbility)
                _jumpLeft = 1f;

            _isCooling = isCooling;
            _charge.enabled = _hasAbility;
            _charge.fillAmount = isCooling && _cooldownSeconds > 0f ? 1f - Mathf.Clamp01(left / _cooldownSeconds) : 1f;
            _charge.color = WithAlpha(_accent, _chargeAlpha);
            _icon.color = WithAlpha(Color.white, isCooling ? _coolingIconAlpha : 1f);
            _seconds.enabled = isCooling;
            if (isCooling)
                ShowSeconds(left);
        }

        private void ShowSeconds(float left) {
            if (left < _tenthsUnderSeconds)
                _seconds.SetText("{0:1}", left);
            else
                _seconds.SetText("{0}", Mathf.CeilToInt(left));
        }

        private static Color WithAlpha(Color color, float alpha) {
            color.a = alpha;
            return color;
        }
    }
}
