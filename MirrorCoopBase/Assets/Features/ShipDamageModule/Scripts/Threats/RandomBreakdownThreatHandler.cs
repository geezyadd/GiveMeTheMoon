using System;
using System.Collections.Generic;
using Features.DirectorModule.Contracts;
using Features.ShipDamageModule.Scripts.Damage;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Contracts;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.ShipDamageModule.Scripts.Threats {
    // Server, the director's card: a random working, breakable module breaks (the helm cannot); the crew mends it with
    // the wrench.
    public sealed class RandomBreakdownThreatHandler : IThreatHandler, IInitializable, IDisposable {
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly IShipModuleCondition _shipModuleCondition;
        private readonly IShipConditionService _shipConditionService;
        private readonly IThreatRegistry _threatRegistry;
        private readonly List<string> _breakable = new();
        private IDisposable _registration;

        public RandomBreakdownThreatHandler(IShipRunBindingModel shipRunBindingModel, IShipModuleCondition shipModuleCondition,
                                            IShipConditionService shipConditionService, IThreatRegistry threatRegistry) {
            _shipRunBindingModel = shipRunBindingModel;
            _shipModuleCondition = shipModuleCondition;
            _shipConditionService = shipConditionService;
            _threatRegistry = threatRegistry;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(ShipDamageThreatIds.RANDOM_BREAKDOWN, this);

        public void Dispose() =>
            _registration?.Dispose();

        public bool CanStart(in ThreatContext context) =>
            CollectBreakable() > 0;

        public IThreatRun Start(in ThreatContext context) {
            if (CollectBreakable() == 0)
                return FinishedThreatRun.Failed;

            string socketId = _breakable[Random.Range(0, _breakable.Count)];
            return _shipConditionService.ServerBreakModule(socketId) ? FinishedThreatRun.Done : FinishedThreatRun.Failed;
        }

        private int CollectBreakable() {
            _breakable.Clear();
            ShipBase ship = _shipRunBindingModel.Ship;
            if (ship == null)
                return 0;

            foreach (ShipSocket socket in ship.Sockets) {
                if (socket.TryGetInstalledModule(out ModuleDefinition module) && module.CanBreak && _shipModuleCondition.IsWorking(socket.SocketId))
                    _breakable.Add(socket.SocketId);
            }

            return _breakable.Count;
        }
    }
}
