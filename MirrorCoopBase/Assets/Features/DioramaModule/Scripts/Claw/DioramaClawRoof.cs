using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Features.DioramaModule.Level;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // An unseen roof under the tops of the pit's walls: a runner climbs higher than any wall of toys (measured), so only the
    // claw may take them up. No jump from the floor meets it. It is not there for who is above it: in the claw, on their way
    // down or on the heap, where the claw has dropped them.
    public sealed class DioramaClawRoof : MonoBehaviour {
        private const float SEARCH_SECONDS = 0.5f;

        [SerializeField] private Collider _solid;
        [Tooltip("The middle of a body whose head is at the roof, metres over the floor.")]
        [SerializeField, Min(0f)] private float _bodyHeight = 3.8f;

        private readonly List<NetworkIdentity> _players = new();
        private float _nextSearchTime;

        // Every physics step, on every peer: the others' copies are bodies there too.
        public void Step(DioramaWater level, bool hasRunner) {
            if (Time.time >= _nextSearchTime)
                FindPlayers();
            _solid.enabled = hasRunner == false && IsAnyAbove(level) == false;
        }

        private bool IsAnyAbove(DioramaWater level) {
            foreach (NetworkIdentity player in _players)
                if (player != null && level.IsInLevel(player)
                    && level.transform.InverseTransformPoint(player.transform.position).y > _bodyHeight)
                    return true;

            return false;
        }

        private void FindPlayers() {
            _nextSearchTime = Time.time + SEARCH_SECONDS;
            _players.Clear();
            foreach (NetworkIdentity identity in NetworkClient.spawned.Values)
                if (identity != null && identity.TryGetComponent(out CharacterMovableBase _))
                    _players.Add(identity);
        }
    }
}
