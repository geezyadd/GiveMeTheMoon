using Features.MvpModule;

namespace Features.DiveModule.UI {
    public abstract class DiveStockNoticeViewBase : ViewBehaviour {
        // Shows the banner for a while, then fades it out.
        public abstract void Show(string title, string subtitle, float seconds);
    }
}
