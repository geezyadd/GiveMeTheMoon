using Features.UpgradeModule;
using Features.WeaponModule.Contracts;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Network;
using Features.WeaponModule.Scripts.Targets;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Hits {
    // The server end of every weapon's hit path: a reported hit on a known target passes the hit rule, then each hit
    // effect of the held weapon is applied to the target. Anything else is dropped without a word.
    public sealed class WeaponHitService : IWeaponHitService {
        private readonly IWeaponHitRule _weaponHitRule;
        private readonly IWeaponTargetLookup _weaponTargetLookup;
        private readonly WeaponCatalog _weaponCatalog;
        private readonly IUpgradeLevelsService _upgrades;

        public WeaponHitService(IWeaponHitRule weaponHitRule, IWeaponTargetLookup weaponTargetLookup, WeaponCatalog weaponCatalog, IUpgradeLevelsService upgrades) {
            _upgrades = upgrades;
            _weaponHitRule = weaponHitRule;
            _weaponTargetLookup = weaponTargetLookup;
            _weaponCatalog = weaponCatalog;
        }

        public WeaponHitVerdict ServerApplyReportedHit(ServerWeaponHolding holding, int reportedWeaponIndex, in WeaponHitReport report, double serverTimeSeconds) {
            if (reportedWeaponIndex < 0 || reportedWeaponIndex >= _weaponCatalog.Weapons.Count)
                return WeaponHitVerdict.WeaponNotHeld;

            if (_weaponTargetLookup.TryGet(report.TargetId, out IWeaponTarget target) == false)
                return WeaponHitVerdict.UnknownTarget;

            WeaponDefinition held = holding.Weapon;
            IUpgradeLevels shooter = held.HasUpgrades ? _upgrades.Of(holding.Shooter) : null;
            // The beam alone only damages: what the bit does to a rock it does up close. The beam hops from any distance.
            bool isBeamAlone = WeaponUpgradeRule.IsBeamAlone(held, Vector3.Distance(holding.Aim.Origin, report.Point));
            WeaponHit hit = new WeaponHit(report.TargetId, report.Point, report.Normal, WeaponUpgradeRule.Damage(held, shooter), holding.Shooter, _weaponCatalog.Weapons[reportedWeaponIndex].Id,
                isBeamAlone ? 0f : WeaponUpgradeRule.DurabilitySharePerHit(held, shooter), isBeamAlone ? held.BeamPlainDamageShare : held.PlainDamageShare,
                held.AirPerCrushingHit, WeaponUpgradeRule.Ricochets(held, shooter),
                WeaponUpgradeRule.RicochetBeams(held, shooter));
            WeaponHitCircumstances circumstances = new WeaponHitCircumstances(held.Id, holding.Aim.Origin, target.IsAlive, serverTimeSeconds);
            WeaponHitVerdict verdict = _weaponHitRule.Evaluate(hit, circumstances, WeaponHitLimits.CreateFor(held, WeaponUpgradeRule.RangeMeters(held, shooter)), holding.Budget);
            if (verdict == WeaponHitVerdict.Accepted)
                ApplyEffects(held, hit, target);

            return verdict;
        }

        private static void ApplyEffects(WeaponDefinition weapon, in WeaponHit hit, IWeaponTarget target) {
            for (int i = 0; i < weapon.HitEffects.Count; i++)
                weapon.HitEffects[i].Apply(hit, target);
        }
    }
}
