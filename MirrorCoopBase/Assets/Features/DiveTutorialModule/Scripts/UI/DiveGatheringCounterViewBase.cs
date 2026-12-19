using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    public abstract class DiveGatheringCounterViewBase : ViewBehaviour {
        public abstract void SetCounterVisible(bool isVisible);

        public abstract void SetCount(int onPlatform, int crew, bool isTogether);

        // Leaves the full count up for a moment, then hides it.
        public abstract void HideAfter(float seconds);
    }
}
