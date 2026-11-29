using System.Collections.Generic;
using Features.WeaponModule.Scripts.Core;
using Features.WeaponModule.Scripts.Hits;
using Features.WeaponModule.Scripts.Shooting;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Network {
    // What one holder remembers of each weapon it has put away (stowed in a slot, taken over by a turret seat): the
    // weapon's shooter with its cooldown and the server's fire rate budget. Taken up again, the weapon goes on from
    // there, its cooldown having run on while it was away, so swapping weapons never skips a cooldown or refills the
    // budget.
    public sealed class WeaponHoldingMemory {
        private readonly Dictionary<IWeapon, Entry> _entries = new Dictionary<IWeapon, Entry>();
        private readonly List<IWeapon> _goneWeapons = new List<IWeapon>();

        public void Remember(IWeapon weapon, WeaponShooter shooter, WeaponShotBudget budget, double nowSeconds) {
            if (weapon != null && shooter != null)
                _entries[weapon] = new Entry(shooter, budget, nowSeconds);
        }

        // The weapon's remembered shooter, moved on by the time it was away with the trigger released; false for a
        // weapon this holder never held.
        public bool TryRecall(IWeapon weapon, double nowSeconds, out WeaponShooter shooter, out WeaponShotBudget budget) {
            ForgetGoneWeapons();
            if (_entries.Remove(weapon, out Entry entry) == false) {
                shooter = null;
                budget = null;
                return false;
            }

            shooter = entry.Shooter;
            budget = entry.Budget;
            float awaySeconds = (float)System.Math.Max(0d, nowSeconds - entry.PutAwaySeconds);
            shooter.Advance(false, awaySeconds, null);
            return true;
        }

        private void ForgetGoneWeapons() {
            _goneWeapons.Clear();
            foreach (IWeapon weapon in _entries.Keys)
                if (weapon is Object unityObject && unityObject == null)
                    _goneWeapons.Add(weapon);

            foreach (IWeapon weapon in _goneWeapons)
                _entries.Remove(weapon);
        }

        private readonly struct Entry {
            public readonly WeaponShooter Shooter;
            public readonly WeaponShotBudget Budget;
            public readonly double PutAwaySeconds;

            public Entry(WeaponShooter shooter, WeaponShotBudget budget, double putAwaySeconds) {
                Shooter = shooter;
                Budget = budget;
                PutAwaySeconds = putAwaySeconds;
            }
        }
    }
}
