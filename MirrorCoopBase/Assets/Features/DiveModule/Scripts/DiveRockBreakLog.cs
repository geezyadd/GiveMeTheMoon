using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;

namespace Features.DiveModule {
    // Server: a broken rock's line in the run's log.
    public static class DiveRockBreakLog {
        public static void Write(IRunLog log, DiveAsteroidHealth rock, DiveAsteroidSizeClass sizeClass, Vector3 centre) {
            Vector3 offset = rock.transform.position - centre;
            float elevation = Mathf.Asin(Mathf.Clamp(offset.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            float seconds = Mathf.Max(0f, Time.time - rock.ServerFirstHitTime);
            int left = sizeClass.CrystalCount - rock.ServerCollectedCount;
            log.Write("rock_broken", rock.ServerLastShooter, $"rock={sizeClass.Name} tool={rock.ServerLastWeaponId} seconds={seconds:0.0} health={rock.MaxHealth:0} worth={sizeClass.CrystalCount * sizeClass.CrystalPrice} experience={sizeClass.Experience} crystals={sizeClass.CrystalCount} left={left} veins={rock.OpenVeinCount}/{rock.VeinCount} distance={offset.magnitude:0} elevation={elevation:0}");
            log.Count("rocks_" + sizeClass.Name, rock.ServerLastShooter);
            if (NetworkServer.spawned.TryGetValue(rock.ServerCollectorNetId, out NetworkIdentity collector))
                log.Count("got_worth", collector.connectionToClient, rock.ServerCollectedCount * sizeClass.CrystalPrice);
        }
    }
}
