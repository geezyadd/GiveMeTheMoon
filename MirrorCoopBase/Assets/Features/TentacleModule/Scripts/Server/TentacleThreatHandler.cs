using System;
using Features.DirectorModule.Contracts;
using Features.ShipImpactModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShipModule.Scripts.Hull;
using Features.TentacleModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TentacleModule.Scripts.Server {
    // Server, the director's card "ship_tentacle_anchor": with no warning a tentacle grabs the cruising ship and holds
    // it until the crew kills it. The card runs until then.
    public sealed class TentacleThreatHandler : IThreatHandler, IInitializable, IDisposable {
        public const string THREAT_ID = "ship_tentacle_anchor";

        private readonly IThreatRegistry _threatRegistry;
        private readonly IShipHullStepSource _shipHullStepSource;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly TentacleServer _tentacleServer;
        private readonly TentacleConfiguration _configuration;
        private IDisposable _registration;

        public TentacleThreatHandler(IThreatRegistry threatRegistry, IShipHullStepSource shipHullStepSource, IReadOnlyShipRunModel shipRunModel,
                                     TentacleServer tentacleServer, TentacleConfiguration configuration) {
            _threatRegistry = threatRegistry;
            _shipHullStepSource = shipHullStepSource;
            _shipRunModel = shipRunModel;
            _tentacleServer = tentacleServer;
            _configuration = configuration;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(THREAT_ID, this);

        public void Dispose() =>
            _registration?.Dispose();

        // Only in cruise, on the server, with no tentacle holding the ship yet.
        public bool CanStart(in ThreatContext context) =>
            NetworkServer.active && _configuration.Prefab != null && _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise
            && _tentacleServer.Anchors.Count == 0 && _shipHullStepSource.TryGetStep(out _);

        public IThreatRun Start(in ThreatContext context) {
            if (!CanStart(context) || !_shipHullStepSource.TryGetStep(out ShipHullStep step) || step.Boxes.Count == 0)
                return FinishedThreatRun.Failed;

            TentacleAnchor anchor = _tentacleServer.Start(step.Ship, PickGrab(step.Ship, step), NetworkTime.time);
            return new TentacleThreatRun(_tentacleServer, anchor.Id);
        }

        private TentacleGrab PickGrab(ShipBase ship, ShipHullStep step) {
            ShipHullBox hull = ShipHullBox.Enclose(step.Boxes);
            float side = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            float along = UnityEngine.Random.Range(-_configuration.LengthShare, _configuration.LengthShare);
            Vector3 edge = new(hull.Center.x + side * hull.HalfExtents.x * 0.9f, hull.Center.y, hull.Center.z + along * hull.HalfExtents.z);
            float deckTop = ship.DeckGeometry != null && ship.DeckGeometry.TryGetDeckSurfaceY(edge, out float surfaceY)
                ? surfaceY
                : hull.Center.y + hull.HalfExtents.y;
            return TentacleGrabRule.Pick(hull.Center, hull.HalfExtents, deckTop, side, along, _configuration.GrabHeightMeters,
                                         _configuration.RootOutMeters, _configuration.RootDownMeters, _configuration.RootBackMeters);
        }
    }
}
