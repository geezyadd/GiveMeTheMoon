using Features.MvpModule;
using Features.WeaponModule.Contracts;

namespace Features.LobbyModule.Scripts {
    // The mark round the crosshair on every hit of the local player's weapon.
    public sealed class WeaponHitMarkPresenter : PresenterBehaviour<WeaponHitMarkViewBase> {
        private readonly LocalWeaponHitModel _localHits;

        public WeaponHitMarkPresenter(LocalWeaponHitModel localHits) =>
            _localHits = localHits;

        protected override void OnViewSet() =>
            _localHits.Hit += Show;

        protected override void OnDisposed() =>
            _localHits.Hit -= Show;

        private void Show(WeaponHitKind kind) =>
            View.ShowHit(kind);
    }
}
