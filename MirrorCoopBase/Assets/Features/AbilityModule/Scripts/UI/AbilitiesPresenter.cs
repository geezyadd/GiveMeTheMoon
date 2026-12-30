using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts.Models;
using Features.HandWeaponModule.Scripts;
using Features.HintModule;
using Features.MvpModule;
using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.AbilityModule.UI {
    // The local player's ability slots: what they bought, in the look of its shop tile, and its cooldown. Shown only in a
    // run, where things can be bought, and not while the actions are locked.
    public sealed class AbilitiesPresenter : PresenterBehaviour<AbilitiesViewBase> {
        private static readonly HintInput[] KEYS = { HintInput.Ability1, HintInput.Ability2 };

        private readonly ShopCatalog _shopCatalog;
        private readonly OwnUpgradesModel _ownUpgrades;
        private readonly LocalAbilitiesModel _abilities;
        private readonly IHintKeyLabelService _keyLabels;
        private readonly PlayerActionLockModel _actionLock;

        public AbilitiesPresenter(ShopCatalog shopCatalog, OwnUpgradesModel ownUpgrades, LocalAbilitiesModel abilities,
            IHintKeyLabelService keyLabels, PlayerActionLockModel actionLock) {
            _actionLock = actionLock;
            _shopCatalog = shopCatalog;
            _ownUpgrades = ownUpgrades;
            _abilities = abilities;
            _keyLabels = keyLabels;
        }

        protected override void OnViewSet() {
            _ownUpgrades.OnChanged += Refresh;
            _abilities.OnChanged += Refresh;
            _actionLock.OnChanged += Refresh;
            for (int slot = 0; slot < AbilitySlots.COUNT; slot++)
                View.SetKey(slot, _keyLabels.GetLabel(KEYS[slot]));

            Refresh();
        }

        protected override void OnDisposed() {
            _ownUpgrades.OnChanged -= Refresh;
            _abilities.OnChanged -= Refresh;
            _actionLock.OnChanged -= Refresh;
        }

        private void Refresh() {
            View.SetShown(_ownUpgrades.Levels.IsRunOn && _actionLock.IsLocked == false);
            for (int slot = 0; slot < AbilitySlots.COUNT; slot++)
                RefreshSlot(slot);
        }

        private void RefreshSlot(int slot) {
            IReadOnlyList<HandWeaponDefinition> handWeapons = _shopCatalog.HandWeapons;
            int ability = AbilitySlots.Find(handWeapons, _ownUpgrades.Levels.HandWeaponsBought, slot);
            if (ability == AbilitySlots.NONE) {
                View.SetEmpty(slot);
                return;
            }

            ShopTreeNode node = _shopCatalog.NodeOfHandWeapon(handWeapons[ability]);
            View.SetCooldown(slot, _abilities.ReadyAt(ability), handWeapons[ability].CooldownSecondsFor(_ownUpgrades.Levels));
            View.SetAbility(slot, node != null ? node.Icon : handWeapons[ability].Icon, node?.Accent ?? Color.white);
        }
    }
}
