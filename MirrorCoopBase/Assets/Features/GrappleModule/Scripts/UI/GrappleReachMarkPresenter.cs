using Features.MvpModule;

namespace Features.GrappleModule.UI {
    // The mark on the crosshair while the rope can reach what the local player looks at.
    public sealed class GrappleReachMarkPresenter : PresenterBehaviour<GrappleReachMarkViewBase> {
        private readonly GrappleReachModel _reachModel;

        public GrappleReachMarkPresenter(GrappleReachModel reachModel) =>
            _reachModel = reachModel;

        protected override void OnViewSet() {
            _reachModel.OnChanged += Refresh;
            _reachModel.OnHooked += PlayHooked;
            Refresh();
        }

        protected override void OnDisposed() {
            _reachModel.OnChanged -= Refresh;
            _reachModel.OnHooked -= PlayHooked;
        }

        private void Refresh() =>
            View.SetInReach(_reachModel.IsInReach);

        private void PlayHooked() =>
            View.PlayHooked();
    }
}
