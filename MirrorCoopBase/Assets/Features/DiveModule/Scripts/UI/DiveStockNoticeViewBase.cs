using Features.MvpModule;

namespace Features.DiveModule.UI {
    public abstract class DiveStockNoticeViewBase : ViewBehaviour {
        // Shows the line for a while, then fades it out.
        public abstract void Show(string text, float seconds);
    }
}
