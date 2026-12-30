using Features.MvpModule;

namespace Features.GrappleModule.UI {
    public abstract class GrappleReachMarkViewBase : ViewBehaviour {
        public abstract void SetInReach(bool isInReach);

        public abstract void PlayHooked();
    }
}
