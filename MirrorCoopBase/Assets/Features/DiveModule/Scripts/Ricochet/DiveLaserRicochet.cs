using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;
using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.DiveModule.Ricochet {
    // The server's laser ricochet: a beam with hops bought burns a rock, and every little while the damage it did since
    // hops on to the nearest rocks around, one after another, each taking a share of it. The light of the hops is drawn
    // on every peer by DiveRicochetTrail.
    public sealed class DiveLaserRicochet {
        // How long the rocks the light may hop to stay objects.
        private const float KEEP_AWAKE_SECONDS = 2f;

        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly DiveRockRegistry _rocks;
        private readonly FarRocks.DiveFarRockWaker _farRocks;
        private readonly Dictionary<PlayerKey, float> _damageSinceHop = new();
        private readonly Dictionary<PlayerKey, float> _nextHopTime = new();
        private readonly List<DiveAsteroidHealth> _visited = new();
        private readonly List<Vector3> _points = new();
        private DiveRicochetTrail _trail;

        public DiveLaserRicochet(DiveAsteroidFieldConfiguration configuration, DiveRockRegistry rocks,
            FarRocks.DiveFarRockWaker farRocks) {
            _farRocks = farRocks;
            _configuration = configuration;
            _rocks = rocks;
        }

        public void Attach(DiveRicochetTrail trail) =>
            _trail = trail;

        public void Detach(DiveRicochetTrail trail) {
            if (_trail == trail)
                _trail = null;
        }

        public void ServerReport(DiveAsteroidHealth from, in WeaponHit hit) {
            _damageSinceHop.TryGetValue(hit.Shooter, out float damage);
            damage += hit.Damage;
            _nextHopTime.TryGetValue(hit.Shooter, out float next);
            if (Time.time < next) {
                _damageSinceHop[hit.Shooter] = damage;
                return;
            }

            _damageSinceHop[hit.Shooter] = 0f;
            _nextHopTime[hit.Shooter] = Time.time + _configuration.RicochetSecondsBetween;
            Hop(from, hit, damage * _configuration.RicochetDamageShare);
        }

        private void Hop(DiveAsteroidHealth from, in WeaponHit hit, float damage) {
            _visited.Clear();
            _points.Clear();
            _visited.Add(from);
            _points.Add(hit.Point);
            Vector3 position = from.transform.position;
            for (int i = 0; i < hit.Ricochets; i++) {
                _farRocks.ServerKeepAwake(position, _configuration.RicochetReach, KEEP_AWAKE_SECONDS);
                DiveAsteroidHealth next = DiveRicochetRule.Nearest(_rocks.Rocks, _visited, position, _configuration.RicochetReach);
                if (next == null)
                    break;

                _visited.Add(next);
                Vector3 target = next.transform.position;
                _points.Add(target);
                next.ServerReceiveHit(new WeaponHit(next.TargetId, target, (position - target).normalized, damage,
                    hit.Shooter, hit.WeaponId));
                position = target;
            }

            if (_points.Count > 1)
                _trail?.ServerFly(_points.ToArray());
        }
    }
}
