using System.Collections.Generic;
using Features.FlightFieldModule.Contracts;
using Features.ShipModule.Scripts;
using Features.TraderModule.Scripts.Configuration;
using Features.TraderModule.Scripts.Core;
using Features.TraderModule.Scripts.Server;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TraderModule.Scripts.Systems {
    // Server: takes the trader's island down once the ship has left it behind, and with the flight field (landing, a
    // wreck, a run reset) or when a new field comes.
    public sealed class TraderPlatformSystem : ITickable, IFieldPoiListener {
        private readonly TraderConfiguration _traderConfiguration;
        private readonly TraderLeftBehindRule _traderLeftBehindRule;
        private readonly TraderPlatformServer _traderPlatformServer;
        private readonly IShipRunBindingModel _shipRunBindingModel;

        public TraderPlatformSystem(TraderConfiguration traderConfiguration, TraderLeftBehindRule traderLeftBehindRule,
                                    TraderPlatformServer traderPlatformServer, IShipRunBindingModel shipRunBindingModel) {
            _traderConfiguration = traderConfiguration;
            _traderLeftBehindRule = traderLeftBehindRule;
            _traderPlatformServer = traderPlatformServer;
            _shipRunBindingModel = shipRunBindingModel;
        }

        public void Tick() {
            if (NetworkServer.active == false || _traderPlatformServer.HasPlatform == false || _shipRunBindingModel.Ship == null)
                return;

            Transform ship = _shipRunBindingModel.Ship.transform;
            if (_traderLeftBehindRule.IsLeftBehind(_traderPlatformServer.Position, ship.position, ship.forward, _traderConfiguration.DespawnDistanceMeters))
                _traderPlatformServer.Despawn();
        }

        public void ServerOnPointsPlaced(IReadOnlyList<FieldPoiPlaced> points) =>
            _traderPlatformServer.Despawn();

        public void ServerOnFieldCleared() =>
            _traderPlatformServer.Despawn();
    }
}
