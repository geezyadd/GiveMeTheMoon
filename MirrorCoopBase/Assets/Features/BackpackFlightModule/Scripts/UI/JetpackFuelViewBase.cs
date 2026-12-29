using Features.MvpModule;

namespace Features.BackpackFlightModule.UI {
    public abstract class JetpackFuelViewBase : ViewBehaviour {
        public abstract void SetBarVisible(bool isVisible);
        // Both in bursts.
        public abstract void SetFuel(float fuel, int jumps, bool isLow);
    }
}
