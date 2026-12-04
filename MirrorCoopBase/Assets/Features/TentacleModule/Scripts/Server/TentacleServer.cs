using System.Collections.Generic;
using Features.ShipModule.Scripts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using Features.TentacleModule.Scripts.Network;
using Mirror;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Server {
    // Server: the tentacles holding the ship. A grab, a jerk and a release go to every peer; the ship is held while
    // any tentacle holds it, from its HoldTime on (TentacleHoldSystem).
    public sealed class TentacleServer {
        private readonly TentacleConfiguration _configuration;
        private readonly List<TentacleAnchor> _anchors = new();
        private int _nextId = 1;

        public IReadOnlyList<TentacleAnchor> Anchors => _anchors;

        public TentacleServer(TentacleConfiguration configuration) =>
            _configuration = configuration;

        public TentacleAnchor Start(ShipBase ship, TentacleGrab grab, double now) {
            double holdTime = now + _configuration.HoldDelaySeconds;
            float reach = _configuration.AnchorPrefab != null ? _configuration.AnchorPrefab.Body.ReachMeters : float.MaxValue;
            Vector3 gripFromPosition = Vector3.Scale(grab.GripLocal, ship.transform.lossyScale);
            TentacleAnchor anchor = new(_nextId++, ship, grab, _configuration.Health, holdTime, holdTime + NextJerkDelay(), reach, gripFromPosition);
            _anchors.Add(anchor);
            NetworkServer.SendToAll(new TentacleSpawnMessage { Id = anchor.Id, GripLocal = grab.GripLocal, RootWorld = grab.RootWorld, RootRotation = grab.RootRotation });
            float distance = Vector3.Distance(grab.RootWorld, ship.transform.TransformPoint(grab.GripLocal));
            Debug.Log($"[Tentacle] {anchor.Id} grabs the ship's bow: cruise speed {ship.CruiseVelocity.magnitude:0.0} m/s, root {distance:0.0} m from the grip now, reach {reach:0.0} m");
            return anchor;
        }

        public bool TryGet(int id, out TentacleAnchor anchor) {
            foreach (TentacleAnchor candidate in _anchors) {
                if (candidate.Id != id)
                    continue;

                anchor = candidate;
                return true;
            }

            anchor = null;
            return false;
        }

        // A weapon or a slap hurt it: at 0 health it lets go.
        public void Damage(int id, float damage) {
            if (TryGet(id, out TentacleAnchor anchor) && anchor.TakeDamage(damage))
                End(anchor, true);
        }

        public void Jerk(TentacleAnchor anchor, double now) {
            anchor.NextJerkTime = now + NextJerkDelay();
            NetworkServer.SendToAll(new TentacleJerkMessage { Id = anchor.Id });
        }

        public void End(TentacleAnchor anchor, bool isKilled) {
            if (!_anchors.Remove(anchor))
                return;

            if (anchor.Ship != null && !IsHolding(anchor.Ship)) {
                anchor.Ship.Hold.Release();
                // The crew fought it off: the ship stays where it is until someone moves the throttle.
                if (isKilled)
                    anchor.Ship.ServerCutThrottle();
            }

            NetworkServer.SendToAll(new TentacleEndMessage { Id = anchor.Id, IsKilled = isKilled });
            Debug.Log($"[Tentacle] {anchor.Id} let go ({(isKilled ? "killed" : "the ship stopped flying")})");
        }

        // It reached out but the grip was too far to hold: it goes away, the ship never stopped.
        public void Miss(TentacleAnchor anchor) {
            if (!_anchors.Remove(anchor))
                return;

            NetworkServer.SendToAll(new TentacleEndMessage { Id = anchor.Id, IsKilled = false });
            Debug.Log($"[Tentacle] {anchor.Id} missed: the grip is beyond its reach");
        }

        // The server stopped: nothing to tell anyone.
        public void Forget() =>
            _anchors.Clear();

        private bool IsHolding(ShipBase ship) {
            foreach (TentacleAnchor anchor in _anchors) {
                if (anchor.Ship == ship)
                    return true;
            }

            return false;
        }

        private double NextJerkDelay() =>
            Random.Range(_configuration.MinJerkIntervalSeconds, _configuration.MaxJerkIntervalSeconds);
    }
}
