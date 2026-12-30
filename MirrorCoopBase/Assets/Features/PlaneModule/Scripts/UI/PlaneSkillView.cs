using Features.AbilityModule.UI;
using Features.HudStyleModule;
using UnityEngine;

namespace Features.PlaneModule.UI {
    // The plane's tile at the bottom left of the HUD, an ability's one, and over it the line of the boost that is left.
    public sealed class PlaneSkillView : PlaneSkillViewBase {
        [SerializeField] private GameObject _content;
        [SerializeField] private AbilitySlotView _slot;
        [SerializeField] private HudLine _boost;
        [SerializeField] private Color _boostColor = Color.white;
        [Tooltip("The line's colour while it is nearly empty.")]
        [SerializeField] private Color _lowBoostColor = Color.red;
        [SerializeField, Range(0f, 1f)] private float _lowBoostShare = 0.2f;

        public override void SetShown(bool isShown) =>
            _content.SetActive(isShown);

        public override void SetTile(Sprite icon, Color accent, string key) {
            _slot.SetKey(key);
            _slot.SetAbility(icon, accent);
        }

        public override void SetUse(double until, float seconds) =>
            _slot.SetUse(until, seconds);

        public override void SetCooldown(double readyAt, float seconds) =>
            _slot.SetCooldown(readyAt, seconds);

        public override void SetBoost(bool isShown, float share) {
            _boost.gameObject.SetActive(isShown);
            _boost.SetShare(share);
            _boost.SetColor(share < _lowBoostShare ? _lowBoostColor : _boostColor);
        }
    }
}
