using Features.MvpModule;
using UnityEngine;

namespace Features.PlaneModule.UI {
    public abstract class PlaneSkillViewBase : ViewBehaviour {
        public abstract void SetShown(bool isShown);
        public abstract void SetTile(Sprite icon, Color accent, string key);
        // until: by Time.timeAsDouble.
        public abstract void SetUse(double until, float seconds);
        public abstract void SetCooldown(double readyAt, float seconds);
        public abstract void SetBoost(bool isShown, float share);
    }
}
