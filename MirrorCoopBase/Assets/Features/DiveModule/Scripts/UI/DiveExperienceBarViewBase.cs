using Features.MvpModule;

namespace Features.DiveModule.UI {
    public abstract class DiveExperienceBarViewBase : ViewBehaviour {
        public abstract void SetBarVisible(bool isVisible);

        public abstract void SetProgress(int tier, int gained, int needed);

        // Experience the crew has just got.
        public abstract void ShowGain(int amount);

        // Nothing is left to open.
        public abstract void SetDone();
    }
}
