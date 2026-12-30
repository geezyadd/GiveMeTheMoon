using Features.MvpModule;

namespace Features.DebugModule.Scripts.UI {
    public abstract class DebugNoticeViewBase : ViewBehaviour {
        public abstract void Show(string text);
    }
}
