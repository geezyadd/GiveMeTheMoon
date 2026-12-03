using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Features.PlayerLifeModule.Scripts;
using Features.PoiPathModule.Core;
using UnityEngine;

namespace Features.PoiPathModule {
    // Server: reads a player's body from the server's own simulated copy of it (PlayerReplicaModule), never from the
    // owner's word: its support, knockdown (the server's own explosion reaction), seat (IsHeld) and drift, and casts
    // down from its middle for the nearest collider that is not the body itself; only a path floor counts, so the
    // ship, an item or another player under the feet does not.
    public sealed class PoiPathBodyProbe : IPoiPathBodyProbe {
        private const int HIT_CAPACITY = 16;

        private readonly PoiPathConfiguration _poiPathConfiguration;
        private readonly RaycastHit[] _hits = new RaycastHit[HIT_CAPACITY];
        private readonly Dictionary<PlayerLifeBody, CharacterMovableBase> _movables = new();

        public PoiPathBodyProbe(PoiPathConfiguration poiPathConfiguration) =>
            _poiPathConfiguration = poiPathConfiguration;

        public PoiPathObservation Observe(PlayerLifeBody body, PoiPathFrame frame, IReadOnlyList<Collider> floors) {
            CharacterMovableBase movable = ReadMovable(body);
            IMovableBody driven = movable.DrivenBody;
            bool isAlive = body.LifeState == PlayerLifeState.Alive;
            bool isOnFeet = isAlive && movable.IsKnockedDown == false && movable.IsHeld == false && movable.IsDrifting == false
                            && driven.HasSupport && StandsOnFloor(body.transform, driven.Position, floors);
            return new PoiPathObservation(isAlive, movable.IsDrifting, isOnFeet, movable.IsKnockedDown, frame.ToLocal(driven.Position));
        }

        public void Forget(PlayerLifeBody body) =>
            _movables.Remove(body);

        private CharacterMovableBase ReadMovable(PlayerLifeBody body) {
            if (_movables.TryGetValue(body, out CharacterMovableBase movable))
                return movable;

            movable = body.GetComponent<CharacterMovableBase>();
            _movables.Add(body, movable);
            return movable;
        }

        private bool StandsOnFloor(Transform self, Vector3 middle, IReadOnlyList<Collider> floors) {
            int count = Physics.RaycastNonAlloc(middle, Vector3.down, _hits, _poiPathConfiguration.FloorProbeDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            Collider nearest = null;
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if (hit.distance >= nearestDistance || hit.collider.transform.IsChildOf(self))
                    continue;

                nearest = hit.collider;
                nearestDistance = hit.distance;
            }

            return nearest != null && IsFloor(nearest, floors);
        }

        private static bool IsFloor(Collider collider, IReadOnlyList<Collider> floors) {
            for (int i = 0; i < floors.Count; i++) {
                if (floors[i] == collider)
                    return true;
            }

            return false;
        }
    }
}
