using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;
using Zenject;

namespace Features.PoiPathModule {
    // Every peer: a light over each player whose walk on the path counts (the synced marks), so everyone sees whose
    // walk is the real one. The lights are the prefab's own children, one per possible player; spare ones are hidden.
    public sealed class PoiPathMarkView : MonoBehaviour {
        [SerializeField] private PoiPath _path;
        [SerializeField] private Transform[] _lights = new Transform[0];

        private IPlayerBodyRegistry _playerBodyRegistry;
        private PoiPathConfiguration _poiPathConfiguration;

        [Inject]
        private void InjectDependencies(IPlayerBodyRegistry playerBodyRegistry, PoiPathConfiguration poiPathConfiguration) {
            _playerBodyRegistry = playerBodyRegistry;
            _poiPathConfiguration = poiPathConfiguration;
        }

        private void LateUpdate() {
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ClientBodies;
            int shown = 0;
            for (int i = 0; i < bodies.Count && shown < _lights.Length; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || IsMarked(body) == false)
                    continue;

                Transform light = _lights[shown];
                light.gameObject.SetActive(true);
                light.position = body.FollowTarget.position + Vector3.up * _poiPathConfiguration.MarkHeight;
                shown++;
            }

            for (int i = shown; i < _lights.Length; i++)
                _lights[i].gameObject.SetActive(false);
        }

        private bool IsMarked(PlayerLifeBody body) {
            IReadOnlyList<string> marked = _path.MarkedPlayers;
            string id = body.Key.Id ?? string.Empty;
            for (int i = 0; i < marked.Count; i++) {
                if (marked[i] == id)
                    return true;
            }

            return false;
        }
    }
}
