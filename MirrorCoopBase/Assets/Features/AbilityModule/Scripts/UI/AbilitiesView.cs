using UnityEngine;

namespace Features.AbilityModule.UI {
    // The ability slots at the bottom left of the HUD, one per key. Only the shown ones take a place in the row, which other
    // skills' tiles (the plane's) stand in too.
    public sealed class AbilitiesView : AbilitiesViewBase {
        [Tooltip("By slot, left to right.")]
        [SerializeField] private AbilitySlotView[] _slots;

        public override void SetShown(bool isShown) {
            foreach (AbilitySlotView slot in _slots)
                slot.SetShown(isShown);
        }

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
