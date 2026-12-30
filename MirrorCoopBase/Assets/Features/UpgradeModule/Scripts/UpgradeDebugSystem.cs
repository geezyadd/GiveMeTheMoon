#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Linq;
using Features.DebugModule.Contracts;
using Zenject;

namespace Features.UpgradeModule {
    // Debug only: a slider per upgrade in the debug window. It sets the player's own value at once, bought or not, to
    // feel it in the game; the shop and the bought levels stay as they are.
    public sealed class UpgradeDebugSystem : IInitializable, IDisposable {
        // The slider goes this many times past the shop's top value.
        private const float PAST_TOP = 2f;
        private const float NO_VALUE = -1f;
        private const string NOT_IN_RUN = "Only in a run.";

        private readonly IDebugActionRegistry _registry;
        private readonly UpgradeCatalog _catalog;
        private readonly OwnUpgradesModel _own;
        private readonly List<IDisposable> _registrations = new();

        public UpgradeDebugSystem(IDebugActionRegistry registry, UpgradeCatalog catalog, OwnUpgradesModel own) {
            _registry = registry;
            _catalog = catalog;
            _own = own;
        }

        public void Initialize() {
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                _registrations.Add(_registry.Register(CreateSlider(i)));

            _registrations.Add(_registry.Register(new DebugActionDefinition(DebugSections.UPGRADES, "Back to what I bought",
                "Every slider goes back to the value of the level bought in the shop.", ReadUnavailableReason, ResetAll)));
        }

        public void Dispose() {
            foreach (IDisposable registration in _registrations)
                registration.Dispose();

            _registrations.Clear();
        }

        private DebugActionDefinition CreateSlider(int index) {
            UpgradeDefinition upgrade = _catalog.Upgrades[index];
            float top = upgrade.Levels.Max(level => level.Value);
            string levels = string.Join(" / ", Enumerable.Range(0, upgrade.Levels.Count).Select(upgrade.FormatValue));
            return new DebugActionDefinition(DebugSections.UPGRADES, upgrade.DisplayName,
                $"{upgrade.Description} In the shop: {levels}. The slider counts only for you.",
                ReadUnavailableReason,
                new DebugActionValue(string.Empty, top, 0f, top * PAST_TOP, () => _own.Levels.ValueOf(upgrade)),
                value => SetValue(index, value));
        }

        private void SetValue(int index, float value) =>
            _own.Player.RequestDebugValue(index, value);

        private void ResetAll() {
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                SetValue(i, NO_VALUE);
        }

        private string ReadUnavailableReason() =>
            _own.Player != null && _own.Levels.IsRunOn ? null : NOT_IN_RUN;
    }
}
#endif
