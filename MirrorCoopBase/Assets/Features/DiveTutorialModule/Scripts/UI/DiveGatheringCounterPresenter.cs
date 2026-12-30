using Features.DiveTutorialModule.Gathering;
using Features.DiveTutorialModule.Gathering.Generated;
using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    // The whole crew sees how many are on the platform, later on the cartridge's island, while it gathers there, and the full
    // count for a moment after.
    public sealed class DiveGatheringCounterPresenter : PresenterBehaviour<DiveGatheringCounterViewBase> {
        private readonly IReadOnlyDiveGatheringModel _platform;
        private readonly IReadOnlyIslandGatheringModel _island;
        private readonly DiveTutorialConfiguration _configuration;

        private bool _isGathering;

        public DiveGatheringCounterPresenter(IReadOnlyDiveGatheringModel platform, IReadOnlyIslandGatheringModel island,
                                             DiveTutorialConfiguration configuration) {
            _platform = platform;
            _island = island;
            _configuration = configuration;
        }

        protected override void OnViewSet() {
            _platform.OnChanged += Refresh;
            _platform.OnAvailableChanged += Refresh;
            _island.OnChanged += Refresh;
            _island.OnAvailableChanged += Refresh;
            Refresh();
        }

        protected override void OnDisposed() {
            _platform.OnChanged -= Refresh;
            _platform.OnAvailableChanged -= Refresh;
            _island.OnChanged -= Refresh;
            _island.OnAvailableChanged -= Refresh;
        }

        private void Refresh() {
            if (_island.IsAvailable && _island.Phase != DiveGatheringPhase.Waiting)
                Show(_island.Phase, _island.OnPlatform, _island.Crew);
            else
                Show(_platform.IsAvailable ? _platform.Phase : DiveGatheringPhase.Waiting, _platform.OnPlatform, _platform.Crew);
        }

        private void Show(DiveGatheringPhase phase, int onPlatform, int crew) {
            bool wasGathering = _isGathering;
            _isGathering = phase == DiveGatheringPhase.Gathering;
            bool hasJustGathered = wasGathering && phase == DiveGatheringPhase.Gathered;
            if (_isGathering || hasJustGathered)
                View.SetCount(onPlatform, crew, DiveGatheringRule.IsTogether(onPlatform, crew));

            if (hasJustGathered)
                View.HideAfter(_configuration.GatheredShownSeconds);
            else if (_isGathering || wasGathering)
                View.SetCounterVisible(_isGathering);
        }
    }
}
