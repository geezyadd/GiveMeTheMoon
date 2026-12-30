using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Features.DiveModule.Places {
    // Puts the islands with air out in the field on the server; the peers get them as network objects.
    public sealed class DiveAirIslands : MonoBehaviour {
        [SerializeField] private NetworkIdentity _island;

        private readonly List<Vector3> _points = new();

        // Where the server has put them.
        public IReadOnlyList<Vector3> Points => _points;

        public void ServerSpawn(IReadOnlyList<Vector3> points) {
            foreach (Vector3 point in points) {
                _points.Add(point);
                NetworkIdentity island = Instantiate(_island, point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
                SceneManager.MoveGameObjectToScene(island.gameObject, gameObject.scene);
                NetworkServer.Spawn(island.gameObject);
            }
        }
    }
}
