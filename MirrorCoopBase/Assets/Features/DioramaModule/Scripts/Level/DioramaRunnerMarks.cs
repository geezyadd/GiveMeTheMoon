using System.Collections.Generic;
using Features.CharacterMovableModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // A mark over everybody who runs in the level, so that the watching player finds them between the walls.
    public sealed class DioramaRunnerMarks : MonoBehaviour {
        private const float SEARCH_SECONDS = 0.5f;

        [SerializeField] private DioramaWater _level;
        [Tooltip("As many as there can be runners.")]
        [SerializeField] private Transform[] _marks;
        [SerializeField] private float _height = 2.6f;
        [Tooltip("The marks point where the runners look.")]
        [SerializeField] private bool _showsLook;
        [SerializeField, Min(0f)] private float _bobMeters = 0.25f;
        [SerializeField, Min(0f)] private float _bobsPerSecond = 1.2f;

        private readonly List<(NetworkIdentity identity, CharacterMovableBase movable)> _players = new();
        private float _nextSearchTime;

        private void LateUpdate() {
            if (Time.time >= _nextSearchTime)
                FindPlayers();

            int used = 0;
            float bob = Mathf.Sin(Time.time * _bobsPerSecond * 2f * Mathf.PI) * _bobMeters;
            foreach ((NetworkIdentity player, CharacterMovableBase movable) in _players) {
                if (used == _marks.Length)
                    break;
                if (player == null || _level.IsInLevel(player) == false)
                    continue;

                _marks[used].gameObject.SetActive(true);
                _marks[used].position = player.transform.position + Vector3.up * (_height + bob);
                if (_showsLook)
                    _marks[used].rotation = Quaternion.Euler(0f, movable.ShownLookYaw, 0f);
                used++;
            }

            for (int i = used; i < _marks.Length; i++)
                _marks[i].gameObject.SetActive(false);
        }

        private void FindPlayers() {
            _nextSearchTime = Time.time + SEARCH_SECONDS;
            _players.Clear();
            foreach (NetworkIdentity identity in NetworkClient.spawned.Values)
                if (identity != null && identity.TryGetComponent(out CharacterMovableBase movable))
                    _players.Add((identity, movable));
        }
    }
}
