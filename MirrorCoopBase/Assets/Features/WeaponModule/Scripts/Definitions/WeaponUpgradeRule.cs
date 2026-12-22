using Features.UpgradeModule;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Definitions {
    // A weapon's numbers with what its holder has bought. The holder is null for one who buys nothing (a pirate).
    public static class WeaponUpgradeRule {
        public static float Damage(WeaponDefinition weapon, IUpgradeLevels holder) =>
            weapon.DamageUpgrade != null && holder != null
                ? weapon.DamagePerHit * holder.ValueOf(weapon.DamageUpgrade)
                : weapon.DamagePerHit;

        public static float RangeMeters(WeaponDefinition weapon, IUpgradeLevels holder) =>
            weapon.BeamUpgrade != null && holder != null
                ? Mathf.Max(weapon.RangeMeters, holder.ValueOf(weapon.BeamUpgrade))
                : weapon.RangeMeters;

        // A shot that strikes past the weapon's own reach is its beam.
        public static bool IsBeam(WeaponDefinition weapon, float strikeMeters) =>
            weapon.BeamUpgrade != null && strikeMeters > weapon.BeamFromMeters;

        public static float LandingBreakSpeed(WeaponDefinition weapon, IUpgradeLevels holder) =>
            IsOn(weapon.LandingBreakUpgrade, holder) ? weapon.LandingBreakSpeed : 0f;

        public static float DurabilitySharePerHit(WeaponDefinition weapon, IUpgradeLevels holder) =>
            IsOn(weapon.CrushUpgrade, holder) ? weapon.DurabilitySharePerHit : 0f;

        public static int Ricochets(WeaponDefinition weapon, IUpgradeLevels holder) =>
            weapon.RicochetUpgrade != null && holder != null
                ? Mathf.Max(0, Mathf.RoundToInt(holder.ValueOf(weapon.RicochetUpgrade)))
                : 0;

        // A number that waits for no upgrade always counts.
        private static bool IsOn(UpgradeDefinition upgrade, IUpgradeLevels holder) =>
            upgrade == null || (holder != null && holder.ValueOf(upgrade) > 0f);
    }
}
