using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.DiveModule.Sectors;
using Features.MvpModule;

namespace Features.DiveModule.UI {
    // The whole crew sees its level and how much experience opens the shop's next stock.
    public sealed class DiveExperienceBarPresenter : PresenterBehaviour<DiveExperienceBarViewBase> {
        private readonly IReadOnlyDiveProgressModel _model;
        private readonly DiveProgressConfiguration _configuration;
        private readonly DiveSectorsConfiguration _sectors;

        public DiveExperienceBarPresenter(IReadOnlyDiveProgressModel model, DiveProgressConfiguration configuration,
            DiveSectorsConfiguration sectors) {
            _sectors = sectors;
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
            if (_model.IsAvailable == false)
                return;

            if (DiveExperienceRule.TryGetNext(_sectors.TierExperience(_model.Crew), _configuration.StartTier, _model.OpenTier,
                    _model.Experience, out int gained, out int needed))
                View.SetProgress(_model.OpenTier, gained, needed);
            else
                View.SetDone();
        }
    }
}
