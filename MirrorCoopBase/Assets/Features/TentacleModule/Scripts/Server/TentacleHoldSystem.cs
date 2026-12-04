using System.Collections.Generic;
using Features.ShipImpactModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Contracts;
using Features.ShipModule.Scripts.Generated;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.Server {
    // Server, every physics step: each tentacle keeps the ship held (its engines push nothing); with a drag speed it
    // drags it back, with a jerk speed it now and then jerks it (a push, a shake on every peer). Both are 0 by
    // default: it only holds the ship still. The ship leaving cruise frees it. When it is time to hold and the grip
    // would stop beyond its taut length, it misses: it lets go without ever holding the ship. A grabber lets go of its
    // player too when the ship leaves cruise.
    public sealed class TentacleHoldSystem : IFixedTickable {
        private readonly TentacleServer _tentacleServer;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyComponentRegistry<ShipImpactSync> _shipImpactSyncRegistry;
        private readonly TentacleConfiguration _configuration;
        private readonly List<TentacleAnchor> _ending = new();
        private readonly HashSet<TentacleAnchor> _missing = new();

        public TentacleHoldSystem(TentacleServer tentacleServer, IReadOnlyShipRunModel shipRunModel,
                                  IReadOnlyComponentRegistry<ShipImpactSync> shipImpactSyncRegistry, TentacleConfiguration configuration) {
            _tentacleServer = tentacleServer;
            _shipRunModel = shipRunModel;
            _shipImpactSyncRegistry = shipImpactSyncRegistry;
            _configuration = configuration;
        }

        public void FixedTick() {
            if (!NetworkServer.active) {
                _tentacleServer.Forget();
                return;
            }

            bool isCruising = _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise;
            EndGrabbers(isCruising);
            IReadOnlyList<TentacleAnchor> anchors = _tentacleServer.Anchors;
            if (anchors.Count == 0)
                return;

            double now = NetworkTime.time;
            _ending.Clear();
            _missing.Clear();
            foreach (TentacleAnchor anchor in anchors) {
                if (!isCruising || anchor.Ship == null || !anchor.Ship.IsFlying) {
                    _ending.Add(anchor);
                    continue;
                }

                Hold(anchor, now);
            }

            foreach (TentacleAnchor anchor in _ending) {
                if (_missing.Contains(anchor))
                    _tentacleServer.Miss(anchor);
                else
                    _tentacleServer.End(anchor, false);
            }
        }

        // A grabber lets go of its player once the ship stops flying.
        private void EndGrabbers(bool isCruising) {
            IReadOnlyList<TentacleGrabber> grabbers = _tentacleServer.Grabbers;
            for (int i = grabbers.Count - 1; i >= 0; i--) {
                TentacleGrabber grabber = grabbers[i];
                if (!isCruising || grabber.Ship == null || !grabber.Ship.IsFlying)
                    _tentacleServer.EndGrabber(grabber.Id, false);
            }
        }

        private void Hold(TentacleAnchor anchor, double now) {
            if (now < anchor.HoldTime)
                return;

            ShipBase ship = anchor.Ship;
            if (!anchor.IsHolding) {
                if (!CanHold(anchor)) {
                    _ending.Add(anchor);
                    _missing.Add(anchor);
                    return;
                }

                anchor.IsHolding = true;
            }

            ship.Hold.Hold(_configuration.BrakeAcceleration, anchor);
            Vector3 drag = DragDirection(ship.transform);
            if (_configuration.DragSpeed > 0f)
                ship.Knockback.SustainKnockback(drag, _configuration.DragSpeed);

            if (_configuration.JerkSpeed <= 0f || now < anchor.NextJerkTime)
                return;

            ship.Knockback.ApplyKnockback(drag * _configuration.JerkSpeed, _configuration.JerkFadeSeconds, _configuration.JerkMaxAcceleration);
            ShipRockImpact shake = new(ShipRockImpactKind.Large, ship.transform.TransformPoint(anchor.Grab.GripLocal), _configuration.JerkShakeStrength);
            foreach (ShipImpactSync sync in _shipImpactSyncRegistry.Items)
                sync.ServerBroadcast(shake);

            _tentacleServer.Jerk(anchor, now);
        }

        // The ship's grip, where the brake would stop it, is within the tentacle's taut length of the root.
        private bool CanHold(TentacleAnchor anchor) {
            ShipBase ship = anchor.Ship;
            Vector3 grip = ship.transform.TransformPoint(anchor.Grab.GripLocal);
            return TentacleReachRule.CanHold(anchor.Grab.RootWorld, grip, ship.CruiseVelocity, _configuration.BrakeAcceleration, anchor.TautMeters);
        }

        // Back along the heading.
        private static Vector3 DragDirection(Transform ship) {
            Vector3 back = -ship.forward;
            back.y = 0f;
            return back.sqrMagnitude < 0.0001f ? Vector3.zero : back.normalized;
        }
    }
}
