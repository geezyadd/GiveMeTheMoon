using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // The field while it is laid out: the rocks placed so far and whether one more fits.
    public sealed class DiveFieldRocks {
        public readonly System.Random Random;
        public readonly DiveAsteroidFieldConfiguration Configuration;
        public readonly List<DiveAsteroidPlacement> Placements = new();
        private readonly DiveFieldGrid _grid = new();
        private readonly Vector3 _centre;
        private readonly int _shapeCount;
        private readonly Func<Vector3, float, bool> _isFree;

        public DiveFieldRocks(System.Random random, DiveAsteroidFieldConfiguration configuration, Vector3 centre,
            int shapeCount, Func<Vector3, float, bool> isFree) {
            Random = random;
            Configuration = configuration;
            _centre = centre;
            _shapeCount = shapeCount;
            _isFree = isFree;
        }

        public bool TryAdd(Vector3 fromCentre, float size, int classIndex) =>
            TryAdd(fromCentre, size, classIndex, Configuration.MinGap);

        // The gap: to the rocks placed so far, edge to edge.
        public bool TryAdd(Vector3 fromCentre, float size, int classIndex, float gap) {
            Vector3 position = _centre + fromCentre;
            if (_grid.IsClear(position, size, gap) == false || IsFree(fromCentre, size * 0.5f + Configuration.MinGap) == false)
                return false;

            Quaternion rotation = Quaternion.Euler(DiveFieldRandom.Range(Random, 0f, 360f),
                DiveFieldRandom.Range(Random, 0f, 360f), DiveFieldRandom.Range(Random, 0f, 360f));
            var rock = new DiveAsteroidPlacement(position, size, rotation, Random.Next(Mathf.Max(_shapeCount, 1)), classIndex);
            Placements.Add(rock);
            _grid.Add(rock);
            return true;
        }

        // Nothing but rocks may be in the way of this ball: what the caller of the layout knows of.
        public bool IsFree(Vector3 fromCentre, float radius) =>
            _isFree == null || _isFree(_centre + fromCentre, radius);

        // How far the nearest rock's edge is.
        public float RoomAt(Vector3 fromCentre) {
            float room = float.PositiveInfinity;
            foreach (DiveAsteroidPlacement other in Placements)
                room = Mathf.Min(room, Vector3.Distance(_centre + fromCentre, other.Position) - other.Size * 0.5f);
            return room;
        }
    }
}
