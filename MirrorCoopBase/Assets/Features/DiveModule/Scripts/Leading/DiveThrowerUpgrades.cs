using Features.UpgradeModule;
using Mirror;

namespace Features.DiveModule.Leading {
    // Server: what an upgrade is worth for whoever threw an orb. Its first value when nobody did (the debug window), or
    // when they have left before it went off.
    internal static class DiveThrowerUpgrades {
        public static float ValueOf(UpgradeDefinition upgrade, uint throwerNetId) =>
            NetworkServer.spawned.TryGetValue(throwerNetId, out NetworkIdentity thrower) && thrower != null
            && thrower.TryGetComponent(out PlayerUpgrades upgrades)
                ? upgrades.ValueOf(upgrade)
                : upgrade.Levels[0].Value;
    }
}
