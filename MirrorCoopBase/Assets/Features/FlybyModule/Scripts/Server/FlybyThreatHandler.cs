using System;
using Features.DirectorModule.Contracts;
using Features.FlybyModule.Scripts.Configuration;
using Features.FlybyModule.Scripts.Core;
using Features.FlybyModule.Scripts.Network;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.FlybyModule.Scripts.Server {
    // Server, the director's positive card "rest_flyby": a neon ship (one of several ships) crosses straight above or below the cruising ship. The
    // card runs until it has passed.
    public sealed class FlybyThreatHandler : IThreatHandler, IInitializable, IDisposable {
        public const string THREAT_ID = "rest_flyby";

        private readonly IThreatRegistry _threatRegistry;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly FlybyConfiguration _flybyConfiguration;
        private readonly FlybyPathPlanner _flybyPathPlanner;
        private readonly FlybyServer _flybyServer;
        private IDisposable _registration;

        public FlybyThreatHandler(IThreatRegistry threatRegistry, IReadOnlyShipRunModel shipRunModel, IShipRunBindingModel shipRunBindingModel,
                                  FlybyConfiguration flybyConfiguration, FlybyPathPlanner flybyPathPlanner, FlybyServer flybyServer) {
            _threatRegistry = threatRegistry;
            _shipRunModel = shipRunModel;
            _shipRunBindingModel = shipRunBindingModel;
            _flybyConfiguration = flybyConfiguration;
            _flybyPathPlanner = flybyPathPlanner;
            _flybyServer = flybyServer;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(THREAT_ID, this);

        public void Dispose() =>
            _registration?.Dispose();

        // Only in cruise, on the server, with no other passing ship still on its way.
        public bool CanStart(in ThreatContext context) =>
            NetworkServer.active && _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise
            && _shipRunBindingModel.Ship != null && _flybyServer.HasShip == false && _flybyConfiguration.ShipPrefabs.Count > 0;

        public IThreatRun Start(in ThreatContext context) {
            if (CanStart(context) == false)
                return FinishedThreatRun.Failed;

            Transform ship = _shipRunBindingModel.Ship.transform;
            NetworkIdentity prefab = _flybyConfiguration.ShipPrefabs[UnityEngine.Random.Range(0, _flybyConfiguration.ShipPrefabs.Count)];
            float halfHeight = prefab.GetComponent<FlybyShip>().HalfHeightMeters;
            _flybyServer.Spawn(prefab.gameObject, _flybyPathPlanner.Plan(halfHeight), ship.position);
            return new FlybyThreatRun(_flybyServer);
        }
    }
}
