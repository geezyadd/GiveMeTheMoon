using System.Collections.Generic;
using Features.PirateModule.Body;
using Features.PirateModule.Island;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // What one pirate's brain works with: its body (controls, position, look), its drift, health and weapon hand, and the islands of
    // its patrol with the one it stands on and the one it flies to. Made by the tree runner on the server and handed to
    // the tree's constructor.
    public sealed class PirateBrainBody {
        public PirateBrainBody(PirateBodyDriver driver, PirateDrift drift, PirateHealth health, PirateWeaponHand hand,
            IReadOnlyList<PiratePatrolIsland> islands, int homeIsland, float attackDistance) {
            Driver = driver;
            Hand = hand;
            Drift = drift;
            Health = health;
            Islands = islands;
            CurrentIsland = homeIsland;
            AttackDistance = attackDistance;
        }

        public PirateBodyDriver Driver { get; }
        public PirateDrift Drift { get; }
        public PirateHealth Health { get; }
        public PirateWeaponHand Hand { get; }
        public IReadOnlyList<PiratePatrolIsland> Islands { get; }
        // It goes for a player this close (0: never, it only patrols).
        public float AttackDistance { get; }
        public PirateMovementControls Controls => Driver.Controls;
        public Vector3 Position => Driver.Position;

        // The island it stands on (-1: none of the patrol's, e.g. it landed elsewhere).
        public int CurrentIsland { get; set; }
        // The island it is going to (-1: none).
        public int TargetIsland { get; set; } = -1;

        public bool TryGetIsland(int index, out PiratePatrolIsland island) {
            island = index >= 0 && index < Islands.Count ? Islands[index] : null;
            return island != null;
        }

        // The patrol island it is over now (the target first), -1 for none.
        public int FindIslandUnder(float margin) {
            Vector3 position = Position;
            if (TryGetIsland(TargetIsland, out PiratePatrolIsland target) && target.IsOver(position, margin))
                return TargetIsland;

            for (int i = 0; i < Islands.Count; i++)
                if (Islands[i].IsOver(position, margin))
                    return i;

            return -1;
        }

        // The patrol island whose bounds are nearest, -1 for none.
        public int FindNearestIsland() =>
            FindNearestIsland(Position);

        public int FindNearestIsland(Vector3 position) {
            int nearest = -1;
            float nearestSqr = float.PositiveInfinity;
            for (int i = 0; i < Islands.Count; i++) {
                float sqr = Islands[i].Bounds.SqrDistance(position);
                if (sqr < nearestSqr) {
                    nearestSqr = sqr;
                    nearest = i;
                }
            }

            return nearest;
        }
    }
}
