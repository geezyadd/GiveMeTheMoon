using System.Collections.Generic;
using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts;
using Features.GrabModule.Scripts;
using Features.PirateModule.Core;
using Features.PirateModule.Island;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // What the pirates see, on the server: the living players' bodies (PlayerLifeModule's server list). Shared by every
    // pirate's tree; it only reads the list, so the player systems do not know about pirates.
    public sealed class PirateSenses {
        // A player's eyes above their body's position, meters.
        private const float EYE_HEIGHT = 1.6f;
        private const int MAX_SIGHT_HITS = 16;
        // A player counts as on an island up to this far over its top (a jump, a short hover), meters.
        private const float ON_ISLAND_HEIGHT = 5f;

        private static readonly RaycastHit[] _sightHits = new RaycastHit[MAX_SIGHT_HITS];

        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IPirateSightRule _sightRule;
        private readonly List<Vector3> _players = new();

        public PirateSenses(IPlayerBodyRegistry playerBodyRegistry, IPirateSightRule sightRule) {
            _playerBodyRegistry = playerBodyRegistry;
            _sightRule = sightRule;
        }

        // The nearest living player within the distance of the watcher.
        public bool TryFindNearestPlayer(Vector3 watcher, float maxDistance, out Vector3 player) {
            _players.Clear();
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body != null && body.LifeState == PlayerLifeState.Alive)
                    _players.Add(body.transform.position);
            }

            if (_sightRule.TryFindNearest(_players, watcher, maxDistance, out int index)) {
                player = _players[index];
                return true;
            }

            player = default;
            return false;
        }

        // Whether any living player has a clear line from their head to the point: rocks hide it, bodies (players,
        // pirates) and items do not.
        public bool CanAnyPlayerSee(Vector3 point) {
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || body.LifeState != PlayerLifeState.Alive)
                    continue;

                Vector3 eye = body.transform.position + Vector3.up * EYE_HEIGHT;
                if (IsHiddenByWorld(eye, point) == false)
                    return true;
            }

            return false;
        }

        // Whether a living player stands on the island: over it, with its rock below and not high above its top.
        public bool IsAnyPlayerOn(PiratePatrolIsland island) {
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || body.LifeState != PlayerLifeState.Alive)
                    continue;

                Vector3 position = body.transform.position;
                if (position.y <= island.Bounds.max.y + ON_ISLAND_HEIGHT && island.IsOver(position, 0f)
                    && island.HasRockBelow(position))
                    return true;
            }

            return false;
        }

        // Whether nothing of the world stands between the two points (bodies and carried items do not count).
        public bool CanSee(Vector3 from, Vector3 to) =>
            IsHiddenByWorld(from, to) == false;

        private static bool IsHiddenByWorld(Vector3 from, Vector3 to) {
            Vector3 direction = to - from;
            float distance = direction.magnitude;
            if (distance < 0.01f)
                return false;

            int count = Physics.RaycastNonAlloc(from, direction / distance, _sightHits, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (IsBodyOrItem(_sightHits[i].collider) == false)
                    return true;

            return false;
        }

        // An awake ragdoll stands outside its character's object, so it is known by its own component.
        private static bool IsBodyOrItem(Collider collider) =>
            collider.GetComponentInParent<CharacterMovableBase>() != null
            || collider.GetComponentInParent<RagdollBody>() != null
            || collider.GetComponentInParent<Grabbable>() != null;
    }
}
