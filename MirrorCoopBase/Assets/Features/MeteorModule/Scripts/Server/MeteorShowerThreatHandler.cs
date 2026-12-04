using System;
using Features.DirectorModule.Contracts;
using Features.MeteorModule.Scripts.Core;
using Features.ShipImpactModule.Scripts;
using Mirror;
using Zenject;

namespace Features.MeteorModule.Scripts.Server {
    // Server, the director's card "ship_meteor_shower": a shower of Amount meteors from in front of the flying ship; the
    // card runs while its meteors fly.
    public sealed class MeteorShowerThreatHandler : IThreatHandler, IInitializable, IDisposable {
        public const string THREAT_ID = "ship_meteor_shower";

        private readonly IThreatRegistry _threatRegistry;
        private readonly IShipHullStepSource _shipHullStepSource;
        private readonly MeteorShowerPlanner _meteorShowerPlanner;
        private readonly MeteorShowerServer _meteorShowerServer;
        private IDisposable _registration;

        public MeteorShowerThreatHandler(IThreatRegistry threatRegistry, IShipHullStepSource shipHullStepSource, MeteorShowerPlanner meteorShowerPlanner,
                                         MeteorShowerServer meteorShowerServer) {
            _threatRegistry = threatRegistry;
            _shipHullStepSource = shipHullStepSource;
            _meteorShowerPlanner = meteorShowerPlanner;
            _meteorShowerServer = meteorShowerServer;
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

            double now = NetworkTime.time;
            MeteorShower shower = _meteorShowerServer.Start(_meteorShowerPlanner.Plan(step.Ship.transform.rotation, now, context.Amount), now);
            return new MeteorShowerThreatRun(_meteorShowerServer, shower);
        }
    }
}
