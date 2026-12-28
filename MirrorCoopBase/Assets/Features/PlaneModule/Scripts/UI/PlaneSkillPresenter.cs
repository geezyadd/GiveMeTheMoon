using Features.CharacterMovableModule.Scripts.Models;
using Features.HintModule;
using Features.MvpModule;
using Features.UpgradeModule;

namespace Features.PlaneModule.UI {
    // The local player's plane tile once the plane is bought: the time left in it, then the cooldown. Like the abilities' ones
    // it is shown in a run and not while the actions are locked, but the plane itself, which locks them, keeps it on the screen.
    public sealed class PlaneSkillPresenter : PresenterBehaviour<PlaneSkillViewBase> {
        private readonly PlaneConfiguration _configuration;
        private readonly LocalPlaneSkillModel _skill;
        private readonly OwnUpgradesModel _ownUpgrades;
        private readonly PlayerActionLockModel _actionLock;
        private readonly IHintKeyLabelService _keyLabels;

        public PlaneSkillPresenter(PlaneConfiguration configuration, LocalPlaneSkillModel skill, OwnUpgradesModel ownUpgrades,
            PlayerActionLockModel actionLock, IHintKeyLabelService keyLabels) {
            _configuration = configuration;
            _skill = skill;
            _ownUpgrades = ownUpgrades;
            _actionLock = actionLock;
            _keyLabels = keyLabels;
        }

        private bool IsBought =>
            _ownUpgrades.Levels.IsRunOn && PlaneModelChoice.BestOf(_configuration.Models, _ownUpgrades.Levels) != PlaneModelChoice.None;

        protected override void OnViewSet() {
            _skill.OnChanged += Refresh;
            _skill.OnBoostChanged += RefreshBoost;
            _ownUpgrades.OnChanged += RefreshShown;
            _actionLock.OnChanged += RefreshShown;
            View.SetTile(_configuration.Skill.Icon, _configuration.Skill.Accent, _keyLabels.GetLabel(HintInput.Ability3));
            Refresh();
            RefreshBoost();
        }

        protected override void OnDisposed() {
            _skill.OnChanged -= Refresh;
            _skill.OnBoostChanged -= RefreshBoost;
            _ownUpgrades.OnChanged -= RefreshShown;
            _actionLock.OnChanged -= RefreshShown;
        }

        private void Refresh() {
            if (_skill.IsInUse)
                View.SetUse(_skill.Until, _skill.Seconds);
            else
                View.SetCooldown(_skill.Until, _skill.Seconds);

            RefreshShown();
        }

        private void RefreshShown() =>
            View.SetShown(_skill.IsInUse || IsBought && _actionLock.IsLocked == false);

        private void RefreshBoost() =>
            View.SetBoost(_skill.IsBoostShown, _skill.BoostShare);
    }
}
