using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;
using Features.WeaponModule.Contracts;
using UnityEngine;

namespace Features.DiveModule.Ricochet {
    // The server's laser ricochet: a beam with hops bought burns a rock, and every little while the damage it did since
    // hops on to the nearest rocks around, one after another, each taking a share of it. A split beam hops on to several
    // rocks at once and goes on from each; no rock is hopped on twice. The light of the hops is drawn on every peer by
    // DiveRicochetTrail.
    public sealed class DiveLaserRicochet {
        // How long the rocks the light may hop to stay objects.
        private const float KEEP_AWAKE_SECONDS = 2f;

        private readonly DiveAsteroidFieldConfiguration _configuration;
        private readonly DiveRockRegistry _rocks;
        private readonly FarRocks.DiveFarRockWaker _farRocks;
        private readonly Dictionary<PlayerKey, float> _damageSinceHop = new();
        private readonly Dictionary<PlayerKey, float> _nextHopTime = new();
        private readonly List<DiveAsteroidHealth> _visited = new();
        private readonly List<List<DiveAsteroidHealth>> _rows = new();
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

        // The whole way is found first and the damage comes after it, so every rock on it is still whole while the points
        // on its surface are found.
        private void Hop(DiveAsteroidHealth from, in WeaponHit hit, float damage) {
            _visited.Clear();
            _visited.Add(from);
            StartRows(from, hit.RicochetBeams);
            // Every row takes its first rock before any takes its second: the nearest ones are shared out.
            for (int hop = 0; hop < hit.Ricochets; hop++)
                for (int i = 0; i < _rows.Count; i++)
                    if (_rows[i].Count == hop + 1)
                        FindNext(_rows[i]);

            for (int i = 0; i < _rows.Count; i++)
                if (_rows[i].Count > 1)
                    _trail?.ServerFly(PointsOf(_rows[i], hit.Point));

            for (int i = 0; i < _rows.Count; i++)
                for (int hop = 1; hop < _rows[i].Count; hop++)
                    Damage(_rows[i][hop - 1], _rows[i][hop], hit, damage);
        }

        private void StartRows(DiveAsteroidHealth from, int count) {
            _rows.Clear();
            for (int i = 0; i < count; i++)
                _rows.Add(new List<DiveAsteroidHealth> { from });
        }

        private void FindNext(List<DiveAsteroidHealth> row) {
            Vector3 position = row[row.Count - 1].transform.position;
            _farRocks.ServerKeepAwake(position, _configuration.RicochetReach, KEEP_AWAKE_SECONDS);
            DiveAsteroidHealth next = DiveRicochetRule.Nearest(_rocks.Rocks, _visited, position, _configuration.RicochetReach);
            if (next == null)
                return;

            _visited.Add(next);
            row.Add(next);
        }

        // The burned point, then for every hop where the light leaves a rock and where it strikes the next one.
        private Vector3[] PointsOf(List<DiveAsteroidHealth> row, Vector3 start) {
            _points.Clear();
            _points.Add(start);
            for (int i = 1; i < row.Count; i++) {
                _points.Add(DiveRockSurface.Facing(row[i - 1], row[i].transform.position));
                _points.Add(DiveRockSurface.Facing(row[i], row[i - 1].transform.position));
            }

            return _points.ToArray();
        }

        private static void Damage(DiveAsteroidHealth from, DiveAsteroidHealth rock, in WeaponHit hit, float damage) {
            Vector3 position = rock.transform.position;
            rock.ServerReceiveHit(new WeaponHit(rock.TargetId, position, (from.transform.position - position).normalized,
                damage, hit.Shooter, hit.WeaponId));
        }
    }
}
