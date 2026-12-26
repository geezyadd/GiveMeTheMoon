using Features.CharacterMovableModule.Scripts.Models;
using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.MvpModule;

namespace Features.DiveModule.UI {
    // The whole crew sees how far the ship is: what the crew earned in this run against the trader's price. Not
    // shown while the player can only move (a mini-game's level).
    public sealed class DiveShipBarPresenter : PresenterBehaviour<DiveShipBarViewBase> {
        private readonly IReadOnlyDiveProgressModel _model;
        private readonly DiveProgressConfiguration _configuration;
        private readonly PlayerActionLockModel _actionLock;

        public DiveShipBarPresenter(IReadOnlyDiveProgressModel model, DiveProgressConfiguration configuration,
                                    PlayerActionLockModel actionLock) {
            _actionLock = actionLock;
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
            if (_model.IsAvailable)
                View.SetProgress(_model.Earned, _configuration.ShipGoal);
        }
    }
}
