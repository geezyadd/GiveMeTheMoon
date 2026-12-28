using System.Collections.Generic;
using UnityEngine;

namespace Features.DroneModule.Flight {
    // One drone's way to its target on the server: straight while nothing is between them, else through the points of a way
    // round, always toward the farthest one it can fly to straight. What drifts into the way makes it look for a new one.
    public sealed class DroneRoute {
        // A target that has moved farther than this from where the way leads needs a new way, metres.
        private const float MOVED_METERS = 3f;
        // This close to a point of the way the drone has passed it, metres.
        private const float PASSED_METERS = 0.5f;

        private readonly List<Vector3> _way = new();
        private readonly DroneObstacles _obstacles;
        private readonly DroneFlightSettings _settings;
        private readonly DronePathSearch _search;
        private readonly DroneStuckWatch _stuck = new();
        private DroneTarget _target;
        // Where the target was when the way to it was started.
        private Vector3 _leadsTo;
        private bool _hasTarget;
        private bool _hasAim;
        private Vector3 _aim;
        private float _untilCheck;

        public DroneRoute(DroneObstacles obstacles, DroneFlightSettings settings) {
            _obstacles = obstacles;
            _settings = settings;
            _search = new DronePathSearch(obstacles, settings);
        }

        // aim: where to fly now, the drone's own place while it looks for a way. isLast: it stops there.
        public DroneFlightState Next(Vector3 position, in DroneTarget target, float deltaTime, out Vector3 aim, out bool isLast) {
            TakeTarget(position, target);
            aim = position;
            isLast = true;
            if (DroneReach.IsThere(_obstacles, position, target)) {
                _stuck.Restart(position);
                return DroneFlightState.Arrived;
            }

            if (_stuck.IsStuck(position, deltaTime, _settings.StuckSeconds)) {
                _hasTarget = false;
                return DroneFlightState.Unreachable;
            }

            _untilCheck -= deltaTime;
            if (_untilCheck <= 0f && _search.IsRunning == false) {
                _untilCheck = _settings.CheckSeconds;
                _hasAim = TryAim(position);
                if (_hasAim == false)
                    _search.Begin(position, target);
            }

            if (_search.IsRunning && _search.Step(_settings.PlacesPerFrame, _way)) {
                _untilCheck = 0f;
                if (_way.Count == 0) {
                    _hasTarget = false;
                    return DroneFlightState.Unreachable;
                }
            }

            if (_hasAim) {
                aim = _aim;
                isLast = _way.Count <= 1;
            }

            return DroneFlightState.Flying;
        }

        // The target is always where it is now: a rock drifts, and a drone that aims at where it was hangs just out of reach.
        private void TakeTarget(Vector3 position, in DroneTarget target) {
            bool isSame = _hasTarget && _target.Body == target.Body
                          && (_leadsTo - target.Point).sqrMagnitude < MOVED_METERS * MOVED_METERS;
            if (_hasTarget == false || _target.Body != target.Body)
                _stuck.Restart(position);

            _target = target;
            if (isSame)
                return;

            _leadsTo = target.Point;
            _hasTarget = true;
            _hasAim = false;
            _untilCheck = 0f;
            _way.Clear();
            _search.Stop();
        }

        private bool TryAim(Vector3 position) {
            if (DroneReach.TryStraight(_obstacles, position, _target, _settings.BodyRadius, out _aim)) {
                _way.Clear();
                return true;
            }

            for (int i = _way.Count - 1; i >= 0; i--) {
                // Here already, and nothing farther on is in sight: the rest of the way is shut.
                if ((_way[i] - position).sqrMagnitude < PASSED_METERS * PASSED_METERS)
                    break;

                if (_obstacles.IsClear(position, _way[i], _settings.BodyRadius, _target.Body) == false)
                    continue;

                _aim = _way[i];
                _way.RemoveRange(0, i);
                return true;
            }

            return false;
        }
    }
}
