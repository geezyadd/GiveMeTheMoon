using Features.MvpModule;

namespace Features.DiveModule.UI {
    public abstract class DiveShipBarViewBase : ViewBehaviour {
        public abstract void SetBarVisible(bool isVisible);

        public abstract void SetProgress(int earned, int goal);
    }
}
