using Features.MvpModule;

namespace Features.OxygenModule.Scripts.UI {
    public abstract class OxygenViewBase : ViewBehaviour {
        public abstract void SetBarVisible(bool isVisible);
        // How many seconds of air the tank holds past the one the player starts with.
        public abstract void SetExtraTankSeconds(float seconds);
        public abstract void SetAir(float share, bool isLow);
        public abstract void SetSeconds(float left, float full);
    }
}
