using System.Collections.Generic;
using Features.BackpackModule;
using Features.RunLogModule.Contracts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.ShopModule.Scripts.Data;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.ShopModule.Scripts.Systems {
    public sealed class ShopPurchaseSystem : IShopPurchaseSystem {
        private readonly IShopPurchaseService _shopPurchaseService;
        private readonly IShopTreeService _shopTreeService;
        private readonly IShopItemSpawnService _shopItemSpawnService;
        private readonly IShopToolHandout _shopToolHandout;
        private readonly IShopAccessService _shopAccessService;
        private readonly IShopModuleSlotRule _shopModuleSlotRule;
        private readonly ShopVisitModel _shopVisitModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly ShopCatalog _shopCatalog;
        private readonly IRunLog _runLog;
        private readonly CrewUpgradesAccess _crewUpgrades;
        private readonly List<ShopModuleSlot> _slots = new List<ShopModuleSlot>();
        private readonly List<ShipSocket> _slotSockets = new List<ShipSocket>();

        public ShopPurchaseSystem(
            IShopPurchaseService shopPurchaseService,
            IShopTreeService shopTreeService,
            IShopItemSpawnService shopItemSpawnService,
            IShopToolHandout shopToolHandout,
            IShopAccessService shopAccessService,
            IShopModuleSlotRule shopModuleSlotRule,
            ShopVisitModel shopVisitModel,
            IReadOnlyShipRunModel shipRunModel,
            IShipRunBindingModel shipRunBindingModel,
            ShopCatalog shopCatalog,
            CrewUpgradesAccess crewUpgrades,
            IRunLog runLog) {
            _runLog = runLog;
            _crewUpgrades = crewUpgrades;
            _shopPurchaseService = shopPurchaseService;
            _shopTreeService = shopTreeService;
            _shopItemSpawnService = shopItemSpawnService;
            _shopToolHandout = shopToolHandout;
            _shopAccessService = shopAccessService;
            _shopModuleSlotRule = shopModuleSlotRule;
            _shopVisitModel = shopVisitModel;
            _shipRunModel = shipRunModel;
            _shipRunBindingModel = shipRunBindingModel;
            _shopCatalog = shopCatalog;
        }

        // The client is not trusted: its window may have stayed open, or the command was sent by hand.
        public void ServerPurchase(ICrewWallet wallet, int entryIndex, IShopBuyer buyer) {
            if (TryGetReachableVisit(buyer, out ShopKioskVisit visit) == false) {
                LogRefusal(buyer, visit, entryIndex);
                return;
            }

            if (buyer.Identity.TryGetComponent(out PlayerUpgrades upgrades) == false)
                return;

            ShopPurchaseResult result = _shopPurchaseService.Evaluate(wallet.Balance, entryIndex, upgrades);
            if (result.Status != ShopPurchaseStatus.Success) {
                _runLog.Write("not_bought", buyer.Identity.connectionToClient, $"entry={entryIndex} why={result.Status} price={result.Price} balance={wallet.Balance}");
                return;
            }

            if (_shopTreeService.IsOpen(entryIndex, upgrades) == false)
                return;

            if (_shopCatalog.TryGetUpgrade(entryIndex, out UpgradeDefinition definition, out int upgrade)) {
                ServerPurchaseUpgrade(wallet, definition, upgrade, result.Price, upgrades);
                return;
            }

            if (_shopCatalog.TryGetBackpackTier(entryIndex, out int tier)) {
                ServerPurchaseBackpack(wallet, tier, result.Price, buyer);
                return;
            }

            ShipItem module = result.ItemPrefab != null ? result.ItemPrefab.GetComponent<ShipItem>() : null;
            if (module != null && module.Module != null) {
                ServerPurchaseModule(wallet, module.Module, result.Price);
                return;
            }

            bool isHandWeapon = _shopCatalog.TryGetHandWeapon(entryIndex, out int handWeapon);
            if (isHandWeapon && ShopToolRule.IsBoughtAbility(_shopCatalog.HandWeapons, upgrades.HandWeaponsBought, _shopCatalog.HandWeapons[handWeapon])) {
                _runLog.Write("not_bought", buyer.Identity.connectionToClient, $"entry={entryIndex} why=AlreadyBought price={result.Price} balance={wallet.Balance}");
                return;
            }

            if (isHandWeapon && _shopToolHandout.ServerCanGive(_shopCatalog.HandWeapons[handWeapon], buyer) == false) {
                _runLog.Write("not_bought", buyer.Identity.connectionToClient, $"entry={entryIndex} why=AlreadyCarried price={result.Price} balance={wallet.Balance}");
                return;
            }

            if (isHandWeapon && ShopToolRule.IsReplaced(_shopCatalog.HandWeapons, upgrades.HandWeaponsBought, _shopCatalog.HandWeapons[handWeapon])) {
                _runLog.Write("not_bought", buyer.Identity.connectionToClient, $"entry={entryIndex} why=Replaced price={result.Price} balance={wallet.Balance}");
                return;
            }

            if (wallet.ServerTrySpend(result.Price) == false)
                return;

            if (isHandWeapon) {
                upgrades.ServerRecordHandWeapons(ShopHandWeaponsBought.With(upgrades.HandWeaponsBought, handWeapon));
                _runLog.Write("bought", buyer.Identity.connectionToClient, $"what={_shopCatalog.HandWeapons[handWeapon].Id} price={result.Price} balance={wallet.Balance}");
                _runLog.Count("spent", buyer.Identity.connectionToClient, result.Price);
                // An ability fills its slot from the record alone (AbilityModule); only a tool is handed out.
                if (_shopCatalog.HandWeapons[handWeapon].IsAbility == false)
                    _shopToolHandout.ServerGive(_shopCatalog.HandWeapons[handWeapon], buyer);

                return;
            }

            _shopItemSpawnService.SpawnAtDelivery(result.ItemPrefab, visit.DeliveryPoint);
        }

        // An upgrade is the buyer's own (or the whole crew's, the radio tower), paid from the crew's money, and works at
        // once: nothing is handed out.
        private void ServerPurchaseUpgrade(ICrewWallet wallet, UpgradeDefinition definition, int upgrade, long price,
            PlayerUpgrades upgrades) {
            if (definition.IsCrewWide && _crewUpgrades.IsReady == false)
                return;

            if (wallet.ServerTrySpend(price) == false)
                return;

            if (definition.IsCrewWide)
                _crewUpgrades.ServerRaise(upgrade);
            else
                upgrades.ServerRaise(upgrade);
            _runLog.Write("bought", upgrades.connectionToClient, $"what={definition.Id} level={upgrades.LevelOf(definition)} value={upgrades.ValueOf(definition)} price={price} balance={wallet.Balance}");
            _runLog.Count("spent", upgrades.connectionToClient, price);
        }

        // A backpack level is the buyer's own: it is not handed out, it goes on the buyer, only the next level after
        // the one they wear.
        private static void ServerPurchaseBackpack(ICrewWallet wallet, int tier, long price, IShopBuyer buyer) {
            if (buyer.Identity == null || buyer.Identity.TryGetComponent(out PlayerBackpack backpack) == false)
                return;

            if (BackpackUpgradeRule.CanUpgrade(backpack.Tier, tier, int.MaxValue) == false)
                return;

            if (wallet.ServerTrySpend(price) == false)
                return;

            backpack.ServerTryUpgradeTo(tier);
        }

        // A ship module is not handed out: it goes straight into the ship, over the cheapest module of its kind.
        private void ServerPurchaseModule(ICrewWallet wallet, ModuleDefinition module, long price) {
            if (TryPickSocket(module, out ShipSocket socket) == false)
                return;

            if (wallet.ServerTrySpend(price) == false)
                return;

            socket.ServerReplaceInstall(module.Id);
            // A module bought here sells back at full price at this station.
            wallet.ServerRecordPurchase(module.Id, _shipRunModel.LoopIndex);
        }

        private bool TryPickSocket(ModuleDefinition module, out ShipSocket socket) {
            socket = null;
            ShipBase ship = _shipRunBindingModel.Ship;
            if (ship == null)
                return false;

            _slots.Clear();
            _slotSockets.Clear();
            foreach (ShipSocket candidate in ship.Sockets) {
                if (candidate == null || candidate.CanReplaceWith(module.SlotType) == false)
                    continue;

                bool occupied = candidate.TryGetInstalledModule(out ModuleDefinition installed);
                _slots.Add(new ShopModuleSlot(occupied, occupied ? installed.Id : null, occupied ? installed.Price : 0));
                _slotSockets.Add(candidate);
            }

            int picked = _shopModuleSlotRule.Pick(_slots, module.Id);
            if (picked < 0)
                return false;

            socket = _slotSockets[picked];
            return true;
        }

        // The buyer's own window was open: to them the kiosk is right there.
        private void LogRefusal(IShopBuyer buyer, ShopKioskVisit visit, int entryIndex) {
            float distance = visit.Kiosk != null ? Vector3.Distance(buyer.Position, visit.Kiosk.position) : -1f;
            _runLog.Problem("purchase_refused", buyer.Identity.connectionToClient, $"entry={entryIndex} alive={buyer.IsAlive} distance={distance:0.0}");
        }

        private bool TryGetReachableVisit(IShopBuyer buyer, out ShopKioskVisit visit) =>
            _shopVisitModel.TryGetVisit(buyer.Identity, out visit)
            && visit.Kiosk != null
            && _shopAccessService.Evaluate(buyer.Position, buyer.IsAlive, visit.Kiosk.position, visit.WorksInFlight, ShopAccessRange.Purchase) == ShopAccessStatus.Allowed;
    }
}
