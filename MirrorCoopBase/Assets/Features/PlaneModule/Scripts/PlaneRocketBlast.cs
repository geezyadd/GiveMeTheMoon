using System.Collections.Generic;
using Features.DiveModule;
using Features.DiveModule.FarRocks;
using Features.NetworkModelModule.Scripts;
using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.PlaneModule {
    // The server's damage of a plane's rocket to the dive's rocks: an explosion's wave only throws things.
    public sealed class PlaneRocketBlast {
        private const string WEAPON_ID = "plane-rocket";
        private const float AWAKE_SECONDS = 1f;

        private readonly DiveRockRegistry _rocks;
        private readonly DiveFarRockWaker _farRocks;
        private readonly List<(DiveAsteroidHealth Rock, float Share)> _reached = new();

        public PlaneRocketBlast(DiveRockRegistry rocks, DiveFarRockWaker farRocks) {
            _rocks = rocks;
            _farRocks = farRocks;
        }

        public void ServerDamageRocks(Vector3 blast, PlaneRocketSettings settings, PlayerKey shooter) {
            _farRocks.ServerKeepAwake(blast, settings.RockRadius, AWAKE_SECONDS);
            // A broken rock leaves the registry and lets smaller ones out into it, so the reached ones are picked first.
            _reached.Clear();
            foreach (DiveAsteroidHealth rock in _rocks.Rocks) {
                float share = rock != null && rock.IsAlive
                    ? PlaneRocketBlastRule.DamageShare(blast, rock.transform.position, rock.transform.localScale.x, settings.RockRadius)
                    : 0f;
                if (share > 0f)
                    _reached.Add((rock, share));
            }

            foreach ((DiveAsteroidHealth rock, float share) in _reached)
                rock.ServerReceiveHit(new WeaponHit(rock.TargetId, blast, (blast - rock.transform.position).normalized,
                    settings.RockDamage * share, shooter, WEAPON_ID));
        }
    }
}
