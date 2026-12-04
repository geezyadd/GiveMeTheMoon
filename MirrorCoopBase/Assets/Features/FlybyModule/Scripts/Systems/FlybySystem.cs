using System.Collections.Generic;
using Features.FlightFieldModule.Contracts;
using Features.FlybyModule.Scripts.Server;
using Features.ShipModule.Scripts;
using Mirror;
using Zenject;

namespace Features.FlybyModule.Scripts.Systems {
    // Server: takes the passing ship down once its pass is over or the run's ship is gone, and with the flight field
    // (landing, a wreck, a run reset) or when a new field comes.
    public sealed class FlybySystem : ITickable, IFieldPoiListener {
        private readonly FlybyServer _flybyServer;
        private readonly IShipRunBindingModel _shipRunBindingModel;

        public FlybySystem(FlybyServer flybyServer, IShipRunBindingModel shipRunBindingModel) {
            _flybyServer = flybyServer;
            _shipRunBindingModel = shipRunBindingModel;
        }

        public void Tick() {
            if (NetworkServer.active == false || _flybyServer.HasShip == false)
                return;

            if (_flybyServer.IsDone || _shipRunBindingModel.Ship == null)
                _flybyServer.Despawn();
        }

        public void ServerOnPointsPlaced(IReadOnlyList<FieldPoiPlaced> points) =>
            _flybyServer.Despawn();

        public void ServerOnFieldCleared() =>
            _flybyServer.Despawn();
    }
}
