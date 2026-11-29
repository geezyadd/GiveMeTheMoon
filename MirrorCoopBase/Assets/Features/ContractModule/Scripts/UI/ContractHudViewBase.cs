using Features.MvpModule;

namespace Features.ContractModule.Scripts.UI {
    public abstract class ContractHudViewBase : ViewBehaviour {
        // The contract's progress line; empty hides it.
        public abstract void SetProgress(string progress);
        // A message shown for a moment over the progress line.
        public abstract void ShowAnnouncement(string message);
    }
}
