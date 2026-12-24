using Features.MvpModule;
using UnityEngine;

namespace Features.AbilityModule.UI {
    public abstract class AbilitiesViewBase : ViewBehaviour {
        public abstract void SetShown(bool isShown);
        public abstract void SetKey(int slot, string key);
        public abstract void SetAbility(int slot, Sprite icon, Color accent);
        public abstract void SetEmpty(int slot);
        // readyAt: by Time.timeAsDouble.
        public abstract void SetCooldown(int slot, double readyAt, float seconds);
    }
}
