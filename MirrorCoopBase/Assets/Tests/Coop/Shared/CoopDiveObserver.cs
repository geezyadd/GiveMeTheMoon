#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using System.Linq;
using Features.DioramaModule.Cartridge;
using Features.DiveModule;
using Features.DiveModule.FarRocks;
using Features.DiveModule.Opening;
using Features.DiveModule.Progress.Generated;
using Features.GrabModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShopModule.Scripts.Generated;
using Features.UpgradeModule;
using Mirror;
using Tests.Shared;
using UnityEngine;

namespace Tests.Coop.Shared {
    // The dive as this process sees it, in one line: the host's and the client's lines are compared.
    public static class CoopDiveObserver {
        private const string NOTHING = "none";

        public static bool IsInDive() {
            DiveOpening opening = Object.FindAnyObjectByType<DiveOpening>();
            return NetworkClient.isConnected && NetworkClient.ready && SessionQueries.LocalPlayer != null && opening != null && opening.IsOver;
        }

        public static string Describe() {
            DiveOpening opening = Object.FindAnyObjectByType<DiveOpening>();
            IReadOnlyDiveProgressModel progress = SessionQueries.Resolve<IReadOnlyDiveProgressModel>();
            string players = string.Join(" | ", Object.FindObjectsByType<PlayerLifeBody>(FindObjectsSortMode.None)
                .OrderBy(body => body.netId).Select(DescribePlayer));
            string cartridges = string.Join(" ", Object.FindObjectsByType<DioramaCartridge>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .OrderBy(cartridge => cartridge.netId).Select(cartridge => $"{cartridge.name}@{cartridge.transform.position:0}"));
            return $"opening over={opening != null && opening.IsOver} skipped={opening != null && opening.IsSkipped} "
                   + $"far rocks={SessionQueries.Resolve<DiveFarRockModel>().RockCount} near rocks={SessionQueries.Resolve<DiveRockRegistry>().Rocks.Count} "
                   + $"tier={progress.OpenTier} blueprints={progress.Blueprints} balance={SessionQueries.Resolve<IReadOnlyWalletModel>().Balance} "
                   + $"cartridges=[{cartridges}] players=[{players}]";
        }

        private static string DescribePlayer(PlayerLifeBody body) {
            PlayerUpgrades upgrades = body.GetComponent<PlayerUpgrades>();
            IReadOnlyList<UpgradeDefinition> catalog = SessionQueries.Resolve<UpgradeCatalog>().Upgrades;
            Grabbable held = body.GetComponent<GrabController>().Held;
            return $"{body.netId}{(body.isLocalPlayer ? " local" : string.Empty)} {body.LifeState} at {body.transform.position:0} "
                   + $"levels={catalog.Sum(upgrades.LevelOf)} tools={upgrades.HandWeaponsBought} "
                   + $"held={(held != null ? held.name : NOTHING)} crystals={body.GetComponent<PlayerCrystals>().Carried}";
        }
    }
}
#endif
