using System.Collections.Generic;
using System.Linq;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.HandWeaponModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using NUnit.Framework;

namespace Features.AbilityModule.Editor.Tests {
    // The abilities the shop sells: each fills its own slot once bought, and has what a launch needs.
    public sealed class AbilitySlotsTests {
        private IReadOnlyList<HandWeaponDefinition> _handWeapons;
        private ShopCatalog _catalog;

        [SetUp]
        public void SetUp() {
            _catalog = AddressableConfigurationLoader.Load<ShopCatalog>(Address.Configurations.ShopCatalog_Default);
            _handWeapons = _catalog.HandWeapons;
        }

        [Test]
        public void WhenNothingIsBought_ThenEverySlotIsEmpty() {
            for (int slot = 0; slot < AbilitySlots.COUNT; slot++)
                Assert.AreEqual(AbilitySlots.NONE, AbilitySlots.Find(_handWeapons, 0, slot));
        }

        [Test]
        public void WhenAnAbilityIsBought_ThenItIsInItsSlot() {
            foreach (int ability in Abilities())
                Assert.AreEqual(ability, AbilitySlots.Find(_handWeapons, ShopHandWeaponsBought.With(0, ability), _handWeapons[ability].AbilitySlot));
        }

        [Test]
        public void WhenTheDrillIsBought_ThenNoSlotIsFilled() {
            int drill = ShopHandWeaponsBought.With(0, 0);

            for (int slot = 0; slot < AbilitySlots.COUNT; slot++)
                Assert.AreEqual(AbilitySlots.NONE, AbilitySlots.Find(_handWeapons, drill, slot));
        }

        [Test]
        public void WhenEveryAbilityIsBought_ThenTheReplacedOnesAreGoneFromTheirSlots() {
            int bought = Abilities().Aggregate(0, ShopHandWeaponsBought.With);
            int[] shown = Enumerable.Range(0, AbilitySlots.COUNT).Select(slot => AbilitySlots.Find(_handWeapons, bought, slot))
                .Where(ability => ability != AbilitySlots.NONE).ToArray();

            CollectionAssert.AreEquivalent(Abilities().Where(ability => ShopToolRule.IsReplaced(_handWeapons, bought, _handWeapons[ability]) == false), shown);
        }

        [Test]
        public void WhenTheShopSellsAnAbility_ThenItCanBeLaunchedAndShown() {
            Assert.IsNotEmpty(Abilities());
            foreach (int ability in Abilities()) {
                HandWeaponDefinition definition = _handWeapons[ability];
                Assert.Less(definition.AbilitySlot, AbilitySlots.COUNT, definition.name);
                Assert.IsNotNull(definition.Weapon.Projectile, definition.name);
                Assert.Greater(definition.CooldownSeconds, 0f, definition.name);
                Assert.IsNotNull(_catalog.NodeOfHandWeapon(definition), definition.name);
            }
        }

        [Test]
        public void WhenACooldownRuns_ThenItIsReadyOnlyAtItsEnd() {
            AbilityCooldowns cooldowns = new();
            Assert.IsTrue(cooldowns.IsReady(1, 0d));

            cooldowns.Start(1, 10d, 5d);

            Assert.IsFalse(cooldowns.IsReady(1, 14d));
            Assert.IsTrue(cooldowns.IsReady(1, 14.8d, early: 0.3d));
            Assert.IsTrue(cooldowns.IsReady(1, 15d));
            Assert.IsTrue(cooldowns.IsReady(2, 11d));
        }

        private IEnumerable<int> Abilities() =>
            Enumerable.Range(0, _handWeapons.Count).Where(i => _handWeapons[i].IsAbility);
    }
}
