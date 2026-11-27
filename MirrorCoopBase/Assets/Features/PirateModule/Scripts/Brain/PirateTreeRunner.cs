using System.Collections.Generic;
using Features.BehaviourTreeModule.Network;
using Features.PirateModule.Body;
using Features.PirateModule.Island;
using Mirror;
using UnityEngine;

namespace Features.PirateModule.Brain {
    // Runs the pirate's tree on the server (NetworkBtTreeRunner). The spawn service tells it its island before the
    // pirate is spawned, so the tree gets the island's walk points when it is built.
    public sealed class PirateTreeRunner : NetworkBtTreeRunner<PirateTree> {
        [SerializeField] private PirateBodyDriver _driver;
        [SerializeField] private PirateDrift _drift;
        [SerializeField] private PirateHealth _health;

        private readonly List<Vector3> _walkPoints = new();
        private Bounds _islandBounds;

        [Server]
        public void ServerSetIsland(PirateIsland island) {
            _walkPoints.Clear();
            _islandBounds = island.RockBounds();
            IReadOnlyList<PirateWalkPoint> points = island.WalkPoints;
            for (int i = 0; i < points.Count; i++)
                if (points[i] != null)
                    _walkPoints.Add(points[i].Position);
        }

        protected override object[] TreeArguments() =>
            new object[] { new PirateBrainBody(_driver, _drift, _health, _walkPoints, _islandBounds) };
    }
}
