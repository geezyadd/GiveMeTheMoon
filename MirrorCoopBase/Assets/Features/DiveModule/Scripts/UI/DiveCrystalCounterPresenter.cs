using Features.MvpModule;

namespace Features.DiveModule.UI {
    // How full the local player's crystal pocket is, as the HUD counter: hidden at none, it swells whenever one more
    // comes in and changes its colour while the pocket is full.
    public sealed class DiveCrystalCounterPresenter : PresenterBehaviour<DiveCrystalCounterViewBase> {
        private readonly DiveCrystalCountModel _model;

        private int _shownCount;

        public DiveCrystalCounterPresenter(DiveCrystalCountModel model) =>
            _model = model;

        protected override void OnViewSet() {
            _model.Changed += Refresh;
            _shownCount = _model.Count;
            Show();
        }

        protected override void OnDisposed() =>
            _model.Changed -= Refresh;

        private void Refresh() {
            bool grew = _model.Count > _shownCount;
            _shownCount = _model.Count;
            Show();
            if (grew)
                View.Pulse();
        }

        private void Show() {
            View.SetCounterVisible(_shownCount > 0);
            View.SetCount(_shownCount, _model.Capacity);
        }
    }
}
