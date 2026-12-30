using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.DiveModule.Sectors;
using Features.MvpModule;

namespace Features.DiveModule.UI {
    // The whole crew sees its level, how much experience opens the shop's next stock and what every broken rock gave. Not
    // shown while the player can only move (a mini-game's level).
    public sealed class DiveExperienceBarPresenter : PresenterBehaviour<DiveExperienceBarViewBase> {
        private readonly IReadOnlyDiveProgressModel _model;
        private readonly DiveProgressConfiguration _configuration;
        private readonly DiveSectorsConfiguration _sectors;
        private readonly PlayerActionLockModel _actionLock;

        // What the bar showed last; -1 before the run's first numbers, so a late joiner is not told of the crew's whole sum.
        private int _shownExperience = -1;

        public DiveExperienceBarPresenter(IReadOnlyDiveProgressModel model, DiveProgressConfiguration configuration,
            DiveSectorsConfiguration sectors, PlayerActionLockModel actionLock) {
            _actionLock = actionLock;
            _sectors = sectors;
            _model = model;
            _configuration = configuration;
        }

        protected override void OnViewSet() {
            _model.OnChanged += Refresh;
            _model.OnAvailableChanged += Refresh;
            _actionLock.OnChanged += Refresh;
            Refresh();
        }

        protected override void OnDisposed() {
            _model.OnChanged -= Refresh;
            _model.OnAvailableChanged -= Refresh;
            _actionLock.OnChanged -= Refresh;
        }

        private void Refresh() {
            View.SetBarVisible(_model.IsAvailable && _actionLock.IsLocked == false);
            if (_model.IsAvailable == false || _model.OpenTier < _configuration.StartTier) {
                _shownExperience = -1;
                return;
            }

            if (_shownExperience >= 0 && _model.Experience > _shownExperience)
                View.ShowGain(_model.Experience - _shownExperience);
            _shownExperience = _model.Experience;

            if (DiveExperienceRule.TryGetNext(_sectors.TierExperience(_model.Crew), _configuration.StartTier, _model.OpenTier,
                    _model.Experience, out int gained, out int needed))
                View.SetProgress(_model.OpenTier, gained, needed);
            else
                View.SetDone();
        }
    }
}
