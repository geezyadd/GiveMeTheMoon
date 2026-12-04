using System.Collections.Generic;
using Features.ShipModule.Scripts;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using Features.TentacleModule.Scripts.Network;
using Mirror;
using UnityEngine;

namespace Features.TentacleModule.Scripts.Server {
    // Server: the tentacles holding the ship and the grabbers that took a player off it. A grab, a jerk and a release
    // go to every peer; the ship is held while any anchor holds it, from its HoldTime on (TentacleHoldSystem). Anchors
    // and grabbers share one id range (a weapon's target id names either).
    public sealed class TentacleServer {
        private readonly TentacleConfiguration _configuration;
        private readonly List<TentacleAnchor> _anchors = new();
        private readonly List<TentacleGrabber> _grabbers = new();
        private int _nextId = 1;

        public IReadOnlyList<TentacleAnchor> Anchors => _anchors;
        public IReadOnlyList<TentacleGrabber> Grabbers => _grabbers;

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

        // A grabber comes out beside the ship (its root fixed in the world) for a player on it; every peer shows it
        // reaching for them, snatching them off and holding them up there until it is knocked off; the ship flies on.
        public TentacleGrabber StartGrabber(ShipBase ship, uint victimNetId, Vector3 rootWorld) {
            TentacleGrabber grabber = new(_nextId++, ship, victimNetId, _configuration.Health);
            _grabbers.Add(grabber);
            NetworkServer.SendToAll(new TentacleGrabberSpawnMessage { Id = grabber.Id, VictimNetId = victimNetId, RootWorld = rootWorld });
            Debug.Log($"[Tentacle] {grabber.Id} grabber reaches for player {victimNetId} from the ship's side");
            return grabber;
        }

        // Holding the ship or a player: not let go yet.
        public bool IsAlive(int id) =>
            TryGet(id, out _) || TryGetGrabber(id, out _);

        // The card is cancelled: it lets go as if the ship stopped flying.
        public void Cancel(int id) {
            if (TryGet(id, out TentacleAnchor anchor))
                End(anchor, false);
            else
                EndGrabber(id, false);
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

        // A weapon, a slap or an explosion hurt it: at 0 health it lets go.
        public void Damage(int id, float damage) {
            if (TryGet(id, out TentacleAnchor anchor)) {
                if (anchor.TakeDamage(damage))
                    End(anchor, true);
            } else if (TryGetGrabber(id, out TentacleGrabber grabber) && grabber.TakeDamage(damage)) {
                EndGrabber(id, true);
            }
        }

        // A grabber lets go: knocked off (every peer drops the player as they are), or it is over (the ship stopped
        // flying, the player is gone, the host's copy never caught them).
        public void EndGrabber(int id, bool isKilled) {
            if (!TryGetGrabber(id, out TentacleGrabber grabber))
                return;

            _grabbers.Remove(grabber);
            NetworkServer.SendToAll(new TentacleEndMessage { Id = id, IsKilled = isKilled });
            Debug.Log($"[Tentacle] {id} grabber let go ({(isKilled ? "knocked off" : "over")})");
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
        public void Forget() {
            _anchors.Clear();
            _grabbers.Clear();
        }

        private bool TryGetGrabber(int id, out TentacleGrabber grabber) {
            foreach (TentacleGrabber candidate in _grabbers) {
                if (candidate.Id != id)
                    continue;

                grabber = candidate;
                return true;
            }

            grabber = null;
            return false;
        }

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
