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
    // Server, every physics step: each tentacle keeps the ship held (its engines push nothing), drags it back towards
    // its side and now and then jerks it (a push, a shake on every peer). The ship leaving cruise frees it.
    public sealed class TentacleHoldSystem : IFixedTickable {
        private readonly TentacleServer _tentacleServer;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyComponentRegistry<ShipImpactSync> _shipImpactSyncRegistry;
        private readonly TentacleConfiguration _configuration;
        private readonly List<TentacleAnchor> _ending = new();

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

            IReadOnlyList<TentacleAnchor> anchors = _tentacleServer.Anchors;
            if (anchors.Count == 0)
                return;

            bool isCruising = _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise;
            double now = NetworkTime.time;
            _ending.Clear();
            foreach (TentacleAnchor anchor in anchors) {
                if (!isCruising || anchor.Ship == null || !anchor.Ship.IsFlying) {
                    _ending.Add(anchor);
                    continue;
                }

                Hold(anchor, now);
            }

            foreach (TentacleAnchor anchor in _ending)
                _tentacleServer.End(anchor, false);
        }

        private void Hold(TentacleAnchor anchor, double now) {
            if (now < anchor.HoldTime)
                return;

            ShipBase ship = anchor.Ship;
            ship.Hold.Hold(_configuration.BrakeAcceleration);
            Vector3 drag = DragDirection(ship.transform, anchor.Grab.Side);
            ship.Knockback.SustainKnockback(drag, _configuration.DragSpeed);
            if (now < anchor.NextJerkTime)
                return;

            ship.Knockback.ApplyKnockback(drag * _configuration.JerkSpeed, _configuration.JerkFadeSeconds, _configuration.JerkMaxAcceleration);
            ShipRockImpact shake = new(ShipRockImpactKind.Large, ship.transform.TransformPoint(anchor.Grab.GripLocal), _configuration.JerkShakeStrength);
            foreach (ShipImpactSync sync in _shipImpactSyncRegistry.Items)
                sync.ServerBroadcast(shake);

            _tentacleServer.Jerk(anchor, now);
        }

        // Back along the heading, turned towards the tentacle's side by the configured share.
        private Vector3 DragDirection(Transform ship, float side) {
            Vector3 back = -ship.forward;
            back.y = 0f;
            Vector3 sideways = ship.right * side;
            sideways.y = 0f;
            Vector3 drag = back.normalized * (1f - _configuration.DragSideShare) + sideways.normalized * _configuration.DragSideShare;
            return drag.sqrMagnitude < 0.0001f ? Vector3.zero : drag.normalized;
        }
    }
}
