using Features.DiveTutorialModule.Gathering;
using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    // Shown from the end of the opening until the local player first stands on the platform.
    public sealed class DiveAirCallPresenter : PresenterBehaviour<DiveAirCallViewBase> {
        private readonly DiveGatheringMarkModel _model;

        public DiveAirCallPresenter(DiveGatheringMarkModel model) =>
            _model = model;

        protected override void OnViewSet() {
            _model.OnFirstFlightChanged += Refresh;
            Refresh();
        }

        protected override void OnDisposed() =>
            _model.OnFirstFlightChanged -= Refresh;

        private void Refresh() =>
            View.SetCallVisible(_model.IsFirstFlight);
    }
}
