using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.MvpModule;

namespace Features.DiveModule.UI {
    // The whole crew sees how far the ship is: what the crew earned in this run against the trader's price.
    public sealed class DiveShipBarPresenter : PresenterBehaviour<DiveShipBarViewBase> {
        private readonly IReadOnlyDiveProgressModel _model;
        private readonly DiveProgressConfiguration _configuration;

        public DiveShipBarPresenter(IReadOnlyDiveProgressModel model, DiveProgressConfiguration configuration) {
            _model = model;
            _configuration = configuration;
        }

        protected override void OnViewSet() {
            _model.OnChanged += Refresh;
            _model.OnAvailableChanged += Refresh;
            Refresh();
        }

        protected override void OnDisposed() {
            _model.OnChanged -= Refresh;
            _model.OnAvailableChanged -= Refresh;
        }

        private void Refresh() {
            View.SetBarVisible(_model.IsAvailable);
            if (_model.IsAvailable)
                View.SetProgress(_model.Earned, _configuration.ShipGoal);
        }
    }
}
