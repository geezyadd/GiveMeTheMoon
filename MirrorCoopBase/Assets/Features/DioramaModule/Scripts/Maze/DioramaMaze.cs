using Features.DioramaModule.Level;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Maze {
    // The maze the runner is talked through. Only its seed is sent; every peer puts the same walls up. After a win there is
    // a new one.
    public sealed class DioramaMaze : DioramaLevelPiece {
        [Tooltip("In the layout's order; baked.")]
        [SerializeField] private GameObject[] _walls;
        [SerializeField] private DioramaWater _level;

        [SyncVar(hook = nameof(OnSeedSynced))] private int _seed;

        public DioramaMazeLayout Layout { get; private set; }

        private void Awake() =>
            Show();

        public override void OnStartServer() =>
            ServerChange();

        public override void OnStartClient() =>
            Show();

        // Whoever is still inside begins again: a wall may stand where they are.
        [Server]
        public override void ServerReturnHome() {
            ServerChange();
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && _level.IsInLevel(connection.identity))
                    _level.ServerReturn(connection.identity);
        }

        private void ServerChange() {
            _seed = Random.Range(1, int.MaxValue);
            Show();
        }

        private void OnSeedSynced(int previous, int current) =>
            Show();

        private void Show() {
            Layout = DioramaMazeLayout.Create(_seed);
            for (int i = 0; i < _walls.Length; i++)
                _walls[i].SetActive(Layout.IsStanding(i));
        }
    }
}
