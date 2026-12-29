using Features.HudStyleModule;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.AbilityModule.UI {
    // One ability slot: a white icon over a thin line in the ability's own colour, with its key under it. On cooldown the
    // icon goes dim, the line fills up again and the seconds are counted; ready again it jumps and its glow flashes. One
    // that lasts (the plane) runs its line down while it is used and beats as its last seconds go. One that has been ready for
    // long without a use jumps now and then: players forget what they bought. An empty slot is not shown.
    public sealed class AbilitySlotView : MonoBehaviour {
        [SerializeField] private RectTransform _tile;
        [SerializeField] private Image _glow;
        [Tooltip("How much of the cooldown is over.")]
        [SerializeField] private HudLine _line;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _seconds;
        [SerializeField] private TMP_Text _key;
        [Header("Look")]
        [SerializeField, Range(0f, 1f)] private float _coolingIconAlpha = 0.12f;
        [Tooltip("The icon behind the seconds while the ability is used.")]
        [SerializeField, Range(0f, 1f)] private float _useIconAlpha = 0.3f;
        [Header("Motion")]
        [Tooltip("The jump of the tile when the ability is bought or ready again, a share of its size.")]
        [SerializeField, Min(0f)] private float _readyJump = 0.18f;
        [SerializeField, Min(0.01f)] private float _readyJumpSeconds = 0.35f;
        [Tooltip("Under this many seconds the count shows tenths.")]
        [SerializeField, Min(0f)] private float _tenthsUnderSeconds = 1f;
        [Tooltip("The tile beats once a second for this long before its use is over, seconds.")]
        [SerializeField, Min(0f)] private float _useWarnSeconds = 5f;

        [Tooltip("Ready and not used for this long, the tile starts to remind of itself with a jump, seconds; 0: never.")]
        [SerializeField, Min(0f)] private float _forgottenSeconds = 20f;
        [Tooltip("Time between two reminders, seconds.")]
        [SerializeField, Min(0.5f)] private float _remindSeconds = 5f;

        private Color _accent = Color.white;
        private bool _hasAbility;
        private bool _isShown = true;
        private bool _isCooling;
        private bool _isInUse;
        private int _beatenSecond;
        private double _readyAt = double.NegativeInfinity;
        private float _cooldownSeconds;
        private float _jumpLeft;
        private float _toReminder;

        public void SetKey(string key) =>
            _key.text = key;

        public void SetAbility(Sprite icon, Color accent) {
            if (_hasAbility == false || _icon.sprite != icon) {
                _jumpLeft = 1f;
                _toReminder = _forgottenSeconds;
            }

            _hasAbility = true;
            _accent = accent;
            _icon.sprite = icon;
            _icon.enabled = true;
            _line.SetColor(accent);
            ShowIfNeeded();
            Refresh();
        }

        public void SetEmpty() {
            _hasAbility = false;
            _isCooling = false;
            ShowIfNeeded();
        }

        public void SetShown(bool isShown) {
            _isShown = isShown;
            ShowIfNeeded();
        }

        // Used until then, for this long in all.
        public void SetUse(double until, float seconds) {
            _isInUse = true;
            _isCooling = false;
            _readyAt = until;
            _cooldownSeconds = seconds;
            Refresh();
        }

        public void SetCooldown(double readyAt, float seconds) {
            _isInUse = false;
            _readyAt = readyAt;
            _cooldownSeconds = seconds;
            Refresh();
        }

        private void Update() {
            if (_hasAbility) {
                Refresh();
                RemindIfForgotten();
            }

            _jumpLeft = Mathf.Max(0f, _jumpLeft - Time.unscaledDeltaTime / _readyJumpSeconds);
            _tile.localScale = Vector3.one * (1f + _readyJump * Mathf.Sin(_jumpLeft * Mathf.PI));
            _glow.color = WithAlpha(_accent, _jumpLeft);
        }

        private void Refresh() {
            float left = Mathf.Max(0f, (float)(_readyAt - Time.timeAsDouble));
            if (_isInUse) {
                ShowUse(Mathf.Min(left, _cooldownSeconds));
                return;
            }

            bool isCooling = _hasAbility && left > 0f;
            if (_isCooling && isCooling == false && _hasAbility)
                _jumpLeft = 1f;

            _isCooling = isCooling;
            _line.SetShare(isCooling && _cooldownSeconds > 0f ? 1f - Mathf.Clamp01(left / _cooldownSeconds) : 1f);
            _icon.color = WithAlpha(Color.white, isCooling ? _coolingIconAlpha : 1f);
            _seconds.enabled = isCooling;
            if (isCooling)
                ShowSeconds(left);
        }

        private void RemindIfForgotten() {
            if (_isCooling || _isInUse || _forgottenSeconds <= 0f) {
                _toReminder = _forgottenSeconds;
                return;
            }

            _toReminder -= Time.unscaledDeltaTime;
            if (_toReminder > 0f)
                return;

            _toReminder = _remindSeconds;
            _jumpLeft = 1f;
        }

        private void ShowIfNeeded() =>
            gameObject.SetActive(_hasAbility && _isShown);

        private void ShowUse(float left) {
            _line.SetShare(_cooldownSeconds > 0f ? left / _cooldownSeconds : 0f);
            _icon.color = WithAlpha(Color.white, _useIconAlpha);
            _seconds.enabled = true;
            ShowSeconds(left);
            int second = Mathf.CeilToInt(left);
            if (left > 0f && left < _useWarnSeconds && second != _beatenSecond) {
                _beatenSecond = second;
                _jumpLeft = 1f;
            }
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
