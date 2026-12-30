#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Linq;
using Features.DebugModule.Contracts;
using Features.DiveModule.Debugging;
using Features.DiveModule.Progress;
using Features.DiveModule.Sectors;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.UpgradeModule;
using Mirror;
using Zenject;

namespace Features.ShopModule.Scripts.Systems {
    // Debug only, host: a button per sector after the first. Every player gets for nothing all that the sectors before it
    // open, and those sectors are swept clean, so the crew stands as if it had just played up to there.
    public sealed class ShopDebugSectorSystem : IInitializable, IDisposable {
        private const string NO_DIVE_REASON = "Only in a dive with sectors.";

        private readonly IDebugActionRegistry _registry;
        private readonly DiveSectorsConfiguration _sectors;
        private readonly DiveProgressConfiguration _progress;
        private readonly DiveSectorJump _jump;
        private readonly ShopCatalog _catalog;
        private readonly IShopToolHandout _toolHandout;
        private readonly CrewUpgradesAccess _crewUpgrades;
        private readonly List<IDisposable> _registrations = new();

        public ShopDebugSectorSystem(IDebugActionRegistry registry, DiveSectorsConfiguration sectors,
            DiveProgressConfiguration progress, DiveSectorJump jump, ShopCatalog catalog, IShopToolHandout toolHandout,
            CrewUpgradesAccess crewUpgrades) {
            _registry = registry;
            _sectors = sectors;
            _progress = progress;
            _jump = jump;
            _catalog = catalog;
            _toolHandout = toolHandout;
            _crewUpgrades = crewUpgrades;
        }

        public void Initialize() {
            for (int i = 1; i < _sectors.Sectors.Count; i++) {
                int sector = i;
                _registrations.Add(_registry.Register(new DebugActionDefinition(DebugSections.SECTORS,
                    $"Go to sector {_sectors.Sectors[i].Name}",
                    "Everybody gets all the goods of the sectors before it, their experience is there and their rocks are gone. There is no way back. Only the host.",
                    ReadUnavailableReason, () => ServerGoTo(sector))));
            }
        }

        public void Dispose() {
            foreach (IDisposable registration in _registrations)
                registration.Dispose();

            _registrations.Clear();
        }

        private string ReadUnavailableReason() {
            if (NetworkServer.active == false)
                return DebugActionReasons.HOST_ONLY;

            return _jump.IsReady ? null : NO_DIVE_REASON;
        }

        private void ServerGoTo(int sector) {
            List<ShopTreeNode> goods = _catalog.Tabs.Where(tab => tab.Tree != null).SelectMany(tab => tab.Tree.Nodes).ToList();
            int tier = _progress.StartTier + _sectors.StepsBefore(sector);
            int lastTier = _progress.StartTier + _sectors.StepsBefore(_sectors.Sectors.Count);
            List<ShopTreeNode> before = goods
                .Where(node => ShopTreeTierRule.TierOf(node, goods, _progress.StartTier, lastTier) <= tier)
                .ToList();

            long worth = 0;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && connection.identity.TryGetComponent(out PlayerUpgrades upgrades)
                    && connection.identity.TryGetComponent(out IShopBuyer buyer))
                    worth += before.Sum(node => ServerGive(node, upgrades, buyer));

            int blueprints = before.Select(node => node.Blueprint).DefaultIfEmpty(0).Max();
            _jump.ServerJump(sector, blueprints, worth);
        }

        // What it would have cost; nothing for what the player has already.
        private long ServerGive(ShopTreeNode node, PlayerUpgrades upgrades, IShopBuyer buyer) =>
            node.IsHandWeapon ? ServerGiveHandWeapon(node, upgrades, buyer) : ServerRaise(node, upgrades);

        private long ServerGiveHandWeapon(ShopTreeNode node, PlayerUpgrades upgrades, IShopBuyer buyer) {
            if (_catalog.TryGetHandWeapon(_catalog.EntryOfHandWeapon(node.HandWeapon), out int index) == false
                || ShopHandWeaponsBought.Contains(upgrades.HandWeaponsBought, index))
                return 0;

            upgrades.ServerRecordHandWeapons(ShopHandWeaponsBought.With(upgrades.HandWeaponsBought, index));
            if (node.HandWeapon.IsAbility == false && _toolHandout.ServerCanGive(node.HandWeapon, buyer))
                _toolHandout.ServerGive(node.HandWeapon, buyer);
            return node.HandWeapon.Price;
        }

        private long ServerRaise(ShopTreeNode node, PlayerUpgrades upgrades) {
            if (_catalog.TryGetUpgrade(_catalog.EntryOfUpgrade(node.Upgrade), out UpgradeDefinition upgrade, out int index) == false
                || (upgrade.IsCrewWide && _crewUpgrades.IsReady == false))
                return 0;

            long worth = 0;
            for (int level = upgrades.LevelOf(upgrade) + 1; level <= node.Level; level++) {
                if (upgrade.IsCrewWide)
                    _crewUpgrades.ServerRaise(index);
                else
                    upgrades.ServerRaise(index);
                worth += upgrade.Levels[level].Price;
            }

            return worth;
        }
    }
}
#endif
