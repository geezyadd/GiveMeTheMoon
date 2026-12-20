using Features.DiveTutorialModule.Gathering;
using Features.DiveTutorialModule.Gathering.Generated;
using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    // The whole crew sees how many are on the platform while it gathers, and the full count for a moment after.
    public sealed class DiveGatheringCounterPresenter : PresenterBehaviour<DiveGatheringCounterViewBase> {
        private readonly IReadOnlyDiveGatheringModel _model;
        private readonly DiveTutorialConfiguration _configuration;

        private bool _isGathering;

        public DiveGatheringCounterPresenter(IReadOnlyDiveGatheringModel model, DiveTutorialConfiguration configuration) {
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
            bool wasGathering = _isGathering;
            _isGathering = _model.IsAvailable && _model.Phase == DiveGatheringPhase.Gathering;
            bool hasJustGathered = wasGathering && _model.IsAvailable && _model.Phase == DiveGatheringPhase.Gathered;
            if (_isGathering || hasJustGathered)
                View.SetCount(_model.OnPlatform, _model.Crew, DiveGatheringRule.IsTogether(_model.OnPlatform, _model.Crew));

            if (hasJustGathered)
                View.HideAfter(_configuration.GatheredShownSeconds);
            else
                View.SetCounterVisible(_isGathering);
        }
    }
}
