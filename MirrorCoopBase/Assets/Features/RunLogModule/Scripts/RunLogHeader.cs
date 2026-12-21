using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Features.DiveModule;
using Features.HandWeaponModule.Scripts;
using Features.OxygenModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;

namespace Features.RunLogModule {
    // The first lines of a run: which build it is and the numbers it is played with, so two runs can be compared.
    public sealed class RunLogHeader {
        private readonly RunLog _log;
        private readonly ShopCatalog _shop;
        private readonly DiveAsteroidFieldConfiguration _field;
        private readonly OxygenConfiguration _oxygen;

        public RunLogHeader(RunLog log, ShopCatalog shop, DiveAsteroidFieldConfiguration field, OxygenConfiguration oxygen) {
            _log = log;
            _shop = shop;
            _field = field;
            _oxygen = oxygen;
        }

        // Which build and whose log it is; the server's time is the clock all the logs of one run share.
        public void WriteStart(string role) {
            // The folder of a build is named after it.
            string folder = Path.GetFileName(Path.GetDirectoryName(Application.dataPath));
            _log.Write("run_started", $"role={role} server_time={NetworkTime.time:0.0} date={DateTime.Now:yyyy-MM-dd_HH:mm:ss} build=\"{folder}\" version={Application.version} guid={Application.buildGUID} editor={Application.isEditor}");
        }

        public void Write() {
            WriteStart("host");
            foreach (UpgradeDefinition upgrade in _shop.Upgrades.Upgrades)
                WriteUpgrade(upgrade);

            foreach (HandWeaponDefinition tool in _shop.HandWeapons)
                _log.Write("config_tool", $"id={tool.Id} price={tool.Price} damage={tool.Weapon.DamagePerHit} per_second={tool.Weapon.ShotsPerSecond} range={tool.Weapon.RangeMeters} share={tool.Weapon.DurabilitySharePerHit} landing={tool.Weapon.LandingBreakSpeed} air_per_crush={tool.Weapon.AirPerCrushingHit}");

            foreach (DiveAsteroidSizeClass rock in _field.SizeClasses)
                _log.Write("config_rock", $"name={rock.Name} count={rock.Count} size={rock.MinSize}-{rock.MaxSize} distance={rock.DistanceShare.x}-{rock.DistanceShare.y} health={rock.Health} crystals={rock.CrystalCount}x{rock.CrystalPrice} shards={rock.ShardCount}x{rock.ShardClassName}");

            _log.Write("config_field", $"seed={_field.Seed} inner={_field.InnerRadius} outer={_field.OuterRadius}");
            _log.Write("config_air", $"first_flight={_oxygen.FirstFlightSeconds} refill={_oxygen.RefillSeconds} damage={_oxygen.SuffocationDamage} tick={_oxygen.SuffocationTickSeconds}");
        }

        private void WriteUpgrade(UpgradeDefinition upgrade) {
            IEnumerable<string> values = upgrade.Levels.Select(level => FormattableString.Invariant($"{level.Value:0.##}"));
            IEnumerable<string> prices = upgrade.Levels.Skip(1).Select(level => level.Price.ToString());
            _log.Write("config_upgrade", $"id={upgrade.Id} values={string.Join("/", values)} prices={string.Join("/", prices)}");
        }
    }
}
