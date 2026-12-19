using Features.MvpModule;

namespace Features.DiveModule.UI {
    public abstract class DiveCrystalCounterViewBase : ViewBehaviour {
        public abstract void SetCounterVisible(bool isVisible);
        public abstract void SetCount(long count);
        // One more crystal came in: the counter swells for a moment.
        public abstract void Pulse();
    }
}
