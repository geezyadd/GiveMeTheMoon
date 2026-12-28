using System.Collections.Generic;
using UnityEngine;

namespace Features.DroneModule.Flight {
    // Looks for a way round to a target, a few places a frame: A* over a loose grid in space that starts at the drone. A
    // step between two places is tried only when its turn comes, and from every place reached the straight way to the
    // target is tried too, so in open space the search ends as soon as the obstacle is behind.
    public sealed class DronePathSearch {
        // Over 1 it heads for the target rather than for the very shortest way.
        private const float HASTE = 1.4f;

        private readonly DroneSearchQueue _queue = new();
        private readonly Dictionary<Vector3Int, Vector3Int> _cameFrom = new();
        private readonly DroneObstacles _obstacles;
        private readonly DroneFlightSettings _settings;
        private DroneTarget _target;
        private Vector3 _start;
        private float _step;

        public bool IsRunning { get; private set; }

        public DronePathSearch(DroneObstacles obstacles, DroneFlightSettings settings) {
            _obstacles = obstacles;
            _settings = settings;
        }

        public void Begin(Vector3 start, in DroneTarget target) {
            _start = start;
            _target = target;
            Begin(Mathf.Clamp(Vector3.Distance(start, target.Point) / 15f, _settings.SearchStep.x, _settings.SearchStep.y));
        }

        public void Stop() =>
            IsRunning = false;

        // True once it is over; way: the points to fly through, the last one within the target's reach, none when there is
        // no way.
        public bool Step(int places, List<Vector3> way) {
            way.Clear();
            for (int i = 0; i < places; i++) {
                if (_queue.Count == 0 || _cameFrom.Count > _settings.MaxPlaces) {
                    // A long step may miss a narrow way.
                    if (_step > _settings.SearchStep.x) {
                        Begin(_settings.SearchStep.x);
                        return false;
                    }

                    IsRunning = false;
                    return true;
                }

                DroneSearchQueue.Entry entry = _queue.TakeCheapest();
                if (_cameFrom.ContainsKey(entry.Place) || CanFly(entry.From, entry.Place) == false)
                    continue;

                _cameFrom.Add(entry.Place, entry.From);
                Vector3 point = PointOf(entry.Place);
                if (DroneReach.TryStraight(_obstacles, point, _target, RadiusFrom(entry.Place), out Vector3 end)) {
                    WriteWay(entry.Place, end, way);
                    IsRunning = false;
                    return true;
                }

                AddNeighbours(entry);
            }

            return false;
        }

        private void Begin(float step) {
            _step = step;
            _queue.Clear();
            _cameFrom.Clear();
            _queue.Add(new DroneSearchQueue.Entry(Vector3Int.zero, Vector3Int.zero, 0f, 0f));
            IsRunning = true;
        }

        private void AddNeighbours(in DroneSearchQueue.Entry entry) {
            for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            for (int z = -1; z <= 1; z++) {
                Vector3Int place = entry.Place + new Vector3Int(x, y, z);
                if (_cameFrom.ContainsKey(place))
                    continue;

                float flown = entry.Flown + new Vector3(x, y, z).magnitude * _step;
                float left = Vector3.Distance(PointOf(place), _target.Point);
                _queue.Add(new DroneSearchQueue.Entry(place, entry.Place, flown, flown + left * HASTE));
            }
        }

        private bool CanFly(Vector3Int from, Vector3Int to) =>
            from == to || _obstacles.IsClear(PointOf(from), PointOf(to), RadiusFrom(from), _target.Body);

        // The drone may be close to something as it starts: there only its body has to get through.
        private float RadiusFrom(Vector3Int place) =>
            place == Vector3Int.zero ? _settings.BodyRadius : _settings.WayRadius;

        private Vector3 PointOf(Vector3Int place) =>
            _start + (Vector3)place * _step;

        private void WriteWay(Vector3Int last, Vector3 end, List<Vector3> way) {
            way.Add(end);
            for (Vector3Int place = last; place != Vector3Int.zero; place = _cameFrom[place])
                way.Add(PointOf(place));
            way.Reverse();
        }
    }
}
