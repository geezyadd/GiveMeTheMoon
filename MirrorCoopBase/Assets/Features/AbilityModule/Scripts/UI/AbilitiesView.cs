using UnityEngine;

namespace Features.AbilityModule.UI {
    // The ability slots at the bottom left of the HUD, one per key.
    public sealed class AbilitiesView : AbilitiesViewBase {
        [SerializeField] private GameObject _content;
        [Tooltip("By slot, left to right.")]
        [SerializeField] private AbilitySlotView[] _slots;

        public override void SetShown(bool isShown) =>
            _content.SetActive(isShown);

        public override void SetKey(int slot, string key) =>
            _slots[slot].SetKey(key);

        public override void SetAbility(int slot, Sprite icon, Color accent) =>
            _slots[slot].SetAbility(icon, accent);

        public override void SetEmpty(int slot) =>
            _slots[slot].SetEmpty();

        public override void SetCooldown(int slot, double readyAt, float seconds) =>
            _slots[slot].SetCooldown(readyAt, seconds);
    }
}
