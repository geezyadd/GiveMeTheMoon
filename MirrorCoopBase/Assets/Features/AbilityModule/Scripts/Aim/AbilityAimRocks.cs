using System.Collections.Generic;
using Features.DiveModule;
using Features.DiveModule.Binding;
using Features.DiveModule.BlackHole;
using UnityEngine;

namespace Features.AbilityModule {
    // Finds the rocks and props an ability would take from the place aimed at, by the rules the abilities themselves use.
    // Works on any peer: the list of rocks (DiveRockRegistry) is the server's only.
    public sealed class AbilityAimRocks {
        private const int MAX_COLLIDERS = 1024;

        private readonly Collider[] _colliders = new Collider[MAX_COLLIDERS];
        private readonly HashSet<DiveAsteroidHealth> _taken = new();

        public void Collect(Vector3 center, in AbilityReach reach, List<DiveAsteroidHealth> rocks) {
            rocks.Clear();
            _taken.Clear();
            int count = Overlap(center, reach.RockMeters);
            for (int i = 0; i < count; i++)
                if (TryGetRock(_colliders[i], out DiveAsteroidHealth rock) && IsTaken(rock, center, reach) && _taken.Add(rock))
                    rocks.Add(rock);

            // Whatever the wave touches is dragged, breakable or not.
            count = Overlap(center, reach.WaveMeters);
            for (int i = 0; i < count; i++)
                if (TryGetRock(_colliders[i], out DiveAsteroidHealth rock) && _taken.Add(rock))
                    rocks.Add(rock);
        }

        private int Overlap(Vector3 center, float radius) =>
            Physics.OverlapSphereNonAlloc(center, radius, _colliders, Physics.AllLayers, QueryTriggerInteraction.Ignore);

        private static bool TryGetRock(Collider collider, out DiveAsteroidHealth rock) {
            rock = null;
            return collider.attachedRigidbody != null && collider.attachedRigidbody.TryGetComponent(out rock);
        }

        private static bool IsTaken(DiveAsteroidHealth rock, Vector3 center, in AbilityReach reach) =>
            reach.TakesEdges
                ? DiveBlackHoleRule.IsCaught(rock, center, reach.RockMeters)
                : DiveBindingRule.IsInReach(rock, center, reach.RockMeters);
    }
}
