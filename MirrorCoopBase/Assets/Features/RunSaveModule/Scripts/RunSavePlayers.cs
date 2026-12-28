using System.Collections.Generic;
using Features.DiveModule;
using Features.NetworkModelModule.Scripts;
using Features.RunLogModule.Contracts;
using Features.RunSaveModule.Data;
using Features.ShopModule.Scripts.Configurations;
using Features.ShopModule.Scripts.Core;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.RunSaveModule {
    // The server's: what each player has in a save. A saved player gets it back when they are here, maybe long after the
    // start; until then, and once they have left, the save keeps the last that is known of them.
    public sealed class RunSavePlayers : MonoBehaviour {
        private readonly Dictionary<string, RunSavePlayer> _known = new();
        private readonly HashSet<string> _waiting = new();
        private IPlayerIdentityService _identities;
        private UpgradeCatalog _catalog;
        private ShopCatalog _shopCatalog;
        private ShopToolReturn _toolReturn;
        private IRunLog _runLog;

        [Inject]
        private void InjectDependencies(IPlayerIdentityService identities, UpgradeCatalog catalog, ShopCatalog shopCatalog,
            ShopToolReturn toolReturn, IRunLog runLog) {
            _identities = identities;
            _catalog = catalog;
            _shopCatalog = shopCatalog;
            _toolReturn = toolReturn;
            _runLog = runLog;
        }

        public void ServerExpect(IEnumerable<RunSavePlayer> players) {
            foreach (RunSavePlayer player in players) {
                _known[player.Key] = player;
                _waiting.Add(player.Key);
            }
        }

        // Gives those who are here now what they had.
        public void ServerRestoreArrived() {
            if (_waiting.Count == 0)
                return;

            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (IsHere(connection, out IShopBuyer buyer) == false || buyer.IsAlive == false)
                    continue;

                string key = _identities.GetKey(connection).Id;
                if (_waiting.Remove(key))
                    Restore(_known[key], connection, buyer);
            }
        }

        public void ServerCapture(RunSaveData data) {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (IsHere(connection, out _) == false)
                    continue;

                string key = _identities.GetKey(connection).Id;
                if (_waiting.Contains(key) == false)
                    _known[key] = Read(key, connection.identity);
            }

            data.Players.AddRange(_known.Values);
        }

        private static bool IsHere(NetworkConnectionToClient connection, out IShopBuyer buyer) {
            buyer = null;
            return connection.isAuthenticated && connection.identity != null && connection.identity.TryGetComponent(out buyer);
        }

        private RunSavePlayer Read(string key, NetworkIdentity identity) {
            var player = new RunSavePlayer { Key = key };
            PlayerUpgrades upgrades = identity.GetComponent<PlayerUpgrades>();
            foreach (UpgradeDefinition upgrade in _catalog.Upgrades)
                if (upgrade.IsCrewWide == false && upgrades.LevelOf(upgrade) > 0)
                    player.Levels[upgrade.Id] = upgrades.LevelOf(upgrade);

            for (int i = 0; i < _shopCatalog.HandWeapons.Count; i++)
                if (ShopHandWeaponsBought.Contains(upgrades.HandWeaponsBought, i))
                    player.HandWeapons.Add(_shopCatalog.HandWeapons[i].Id);

            PlayerCrystals crystals = identity.GetComponent<PlayerCrystals>();
            player.Crystals = crystals.Carried;
            player.CrystalsWorth = crystals.Worth;
            return player;
        }

        private void Restore(RunSavePlayer player, NetworkConnectionToClient connection, IShopBuyer buyer) {
            PlayerUpgrades upgrades = connection.identity.GetComponent<PlayerUpgrades>();
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                if (player.Levels.TryGetValue(_catalog.Upgrades[i].Id, out int level))
                    for (int raised = upgrades.LevelOf(_catalog.Upgrades[i]); raised < level; raised++)
                        upgrades.ServerRaise(i);

            RestoreTools(player, upgrades, buyer);
            PlayerCrystals crystals = connection.identity.GetComponent<PlayerCrystals>();
            crystals.ServerTake(crystals.Worth);
            crystals.ServerAdd(player.Crystals, player.CrystalsWorth);
            _runLog.Write("player_restored", connection, $"upgrades={player.Levels.Count} tools={player.HandWeapons.Count} crystals={player.Crystals}");
        }

        // The drill goes back into the hand; an ability works from the record alone.
        private void RestoreTools(RunSavePlayer player, PlayerUpgrades upgrades, IShopBuyer buyer) {
            int bought = 0;
            for (int i = 0; i < _shopCatalog.HandWeapons.Count; i++)
                if (player.HandWeapons.Contains(_shopCatalog.HandWeapons[i].Id))
                    bought = ShopHandWeaponsBought.With(bought, i);

            upgrades.ServerRecordHandWeapons(bought);
            _toolReturn.ServerGiveBought(upgrades, buyer);
        }
    }
}
