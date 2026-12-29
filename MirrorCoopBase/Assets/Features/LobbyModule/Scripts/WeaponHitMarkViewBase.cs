using Features.MvpModule;
using Features.WeaponModule.Contracts;

namespace Features.LobbyModule.Scripts {
    public abstract class WeaponHitMarkViewBase : ViewBehaviour {
        public abstract void ShowHit(WeaponHitKind kind);
    }
}
