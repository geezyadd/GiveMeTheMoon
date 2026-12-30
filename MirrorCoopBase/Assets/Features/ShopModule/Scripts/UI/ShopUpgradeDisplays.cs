using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.UI {
    // An upgrade's row in the shop window: the level this player has and what the next one gives.
    public sealed class ShopUpgradeDisplays {
        private const string LEVEL_FORMAT = "Level {0} of {1}";
        private const string NEXT_FORMAT = "Now {0}   Next {1}";
        private const string TOP_FORMAT = "Now {0}";
        private const string PRICE_FORMAT = "{0:N0}";

        private readonly OwnUpgradesModel _ownUpgrades;

        public ShopUpgradeDisplays(OwnUpgradesModel ownUpgrades) =>
            _ownUpgrades = ownUpgrades;

        // No price to sort by: the rows keep the catalog's order while the prices grow.
        public ShopItemDisplay Create(UpgradeDefinition upgrade, int tab) {
            int level = _ownUpgrades.Levels.LevelOf(upgrade);
            bool hasNext = _ownUpgrades.Levels.TryGetNext(upgrade, out UpgradeLevel next);
            string now = upgrade.FormatValue(level);
            return new ShopItemDisplay(
                upgrade.DisplayName,
                string.Format(LEVEL_FORMAT, level + 1, upgrade.Levels.Count),
                hasNext ? string.Format(NEXT_FORMAT, now, upgrade.FormatValue(level + 1)) : string.Format(TOP_FORMAT, now),
                upgrade.Description,
                hasNext ? string.Format(PRICE_FORMAT, next.Price) : string.Empty,
                upgrade.Icon,
                tab);
        }
    }
}
