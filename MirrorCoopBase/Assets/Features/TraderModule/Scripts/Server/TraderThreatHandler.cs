using System;
using Features.DirectorModule.Contracts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.TraderModule.Scripts.Configuration;
using Features.TraderModule.Scripts.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TraderModule.Scripts.Server {
    // Server, the director's positive card "rest_trader": a trader's island with a working shop kiosk appears ahead of
    // the cruising ship, below its flight plane. The card runs until the island is gone.
    public sealed class TraderThreatHandler : IThreatHandler, IInitializable, IDisposable {
        public const string THREAT_ID = "rest_trader";
        private const string LOG_PREFIX = "[Trader] ";

        private readonly IThreatRegistry _threatRegistry;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly TraderConfiguration _traderConfiguration;
        private readonly TraderPlacement _traderPlacement;
        private readonly TraderPlatformServer _traderPlatformServer;
        private IDisposable _registration;

        public TraderThreatHandler(IThreatRegistry threatRegistry, IReadOnlyShipRunModel shipRunModel, IShipRunBindingModel shipRunBindingModel,
                                   TraderConfiguration traderConfiguration, TraderPlacement traderPlacement, TraderPlatformServer traderPlatformServer) {
            _threatRegistry = threatRegistry;
            _shipRunModel = shipRunModel;
            _shipRunBindingModel = shipRunBindingModel;
            _traderConfiguration = traderConfiguration;
            _traderPlacement = traderPlacement;
            _traderPlatformServer = traderPlatformServer;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(THREAT_ID, this);

        public void Dispose() =>
            _registration?.Dispose();

        // Only in cruise, on the server, with no trader of this flight still standing.
        public bool CanStart(in ThreatContext context) =>
            NetworkServer.active && _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise
            && _shipRunBindingModel.Ship != null && _traderPlatformServer.HasPlatform == false;

        public IThreatRun Start(in ThreatContext context) {
            if (CanStart(context) == false)
                return FinishedThreatRun.Failed;

            Transform ship = _shipRunBindingModel.Ship.transform;
            if (_traderPlacement.TryPlace(ship.position, ship.forward, out Pose pose) == false) {
                Debug.Log($"{LOG_PREFIX}no place clear of rocks ahead of the ship");
                return FinishedThreatRun.Failed;
            }

            _traderPlatformServer.Spawn(_traderConfiguration.PlatformPrefab.gameObject, pose);
            return new TraderThreatRun(_traderPlatformServer);
        }
    }
}
