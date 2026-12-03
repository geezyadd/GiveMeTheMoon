using System;
using Features.DirectorModule.Contracts;
using Features.MeteorModule.Scripts.Core;
using Features.ShipImpactModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.MeteorModule.Scripts.Server {
    // Server, the director's card "ship_meteor_shower": a shower of Amount meteors from in front of the flying ship.
    public sealed class MeteorShowerThreatHandler : IThreatHandler, IInitializable, IDisposable {
        public const string THREAT_ID = "ship_meteor_shower";

        private readonly IThreatRegistry _threatRegistry;
        private readonly IShipHullStepSource _shipHullStepSource;
        private readonly MeteorShowerPlanner _meteorShowerPlanner;
        private readonly MeteorShowerServer _meteorShowerServer;
        private readonly MeteorShipVelocity _meteorShipVelocity;
        private IDisposable _registration;

        public MeteorShowerThreatHandler(IThreatRegistry threatRegistry, IShipHullStepSource shipHullStepSource, MeteorShowerPlanner meteorShowerPlanner,
                                         MeteorShowerServer meteorShowerServer, MeteorShipVelocity meteorShipVelocity) {
            _threatRegistry = threatRegistry;
            _shipHullStepSource = shipHullStepSource;
            _meteorShowerPlanner = meteorShowerPlanner;
            _meteorShowerServer = meteorShowerServer;
            _meteorShipVelocity = meteorShipVelocity;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(THREAT_ID, this);

        public void Dispose() =>
            _registration?.Dispose();

        // Only for a flying ship (takeoff, cruise, landing) on the server.
        public bool CanStart(in ThreatContext context) =>
            NetworkServer.active && _shipHullStepSource.TryGetStep(out _);

        public IThreatRun Start(in ThreatContext context) {
            if (!NetworkServer.active || !_shipHullStepSource.TryGetStep(out ShipHullStep step))
                return FinishedThreatRun.Failed;

            Transform ship = step.Ship.transform;
            MeteorShowerPlan plan = _meteorShowerPlanner.Plan(new Pose(ship.position, ship.rotation), _meteorShipVelocity.Velocity, NetworkTime.time, context.Amount);
            _meteorShowerServer.Start(plan);
            return FinishedThreatRun.Done;
        }
    }
}
