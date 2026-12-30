using Features.MvpModule;

namespace Features.DiveModule.UI {
    public abstract class DiveExperienceBarViewBase : ViewBehaviour {
        public abstract void SetBarVisible(bool isVisible);

        public abstract void SetProgress(int tier, int gained, int needed);

        // Nothing is left to open.
        public abstract void SetDone();
    }
}
