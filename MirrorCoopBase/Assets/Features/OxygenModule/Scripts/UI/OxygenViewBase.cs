using Features.MvpModule;

namespace Features.OxygenModule.Scripts.UI {
    public abstract class OxygenViewBase : ViewBehaviour {
        public abstract void SetBarVisible(bool isVisible);
        public abstract void SetAir(float share, bool isLow);
    }
}
