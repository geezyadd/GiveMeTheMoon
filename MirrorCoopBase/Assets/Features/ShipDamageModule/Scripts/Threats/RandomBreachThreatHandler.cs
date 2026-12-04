using System;
using System.Collections.Generic;
using Features.DirectorModule.Contracts;
using Features.ShipDamageModule.Scripts.Damage;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Contracts;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.ShipDamageModule.Scripts.Threats {
    // Server, the director's card: a random closed hull damage point breaks open and leaks; the crew patches it with
    // the hammer.
    public sealed class RandomBreachThreatHandler : IThreatHandler, IInitializable, IDisposable {
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly IShipBreachCondition _shipBreachCondition;
        private readonly IShipConditionService _shipConditionService;
        private readonly IReadOnlyComponentRegistry<ShipHullDamagePoint> _shipHullDamagePointRegistry;
        private readonly IThreatRegistry _threatRegistry;
        private readonly List<string> _closed = new();
        private IDisposable _registration;

        public RandomBreachThreatHandler(IShipRunBindingModel shipRunBindingModel, IShipBreachCondition shipBreachCondition,
                                         IShipConditionService shipConditionService,
                                         IReadOnlyComponentRegistry<ShipHullDamagePoint> shipHullDamagePointRegistry,
                                         IThreatRegistry threatRegistry) {
            _shipRunBindingModel = shipRunBindingModel;
            _shipBreachCondition = shipBreachCondition;
            _shipConditionService = shipConditionService;
            _shipHullDamagePointRegistry = shipHullDamagePointRegistry;
            _threatRegistry = threatRegistry;
        }

        public void Initialize() =>
            _registration = _threatRegistry.Register(ShipDamageThreatIds.RANDOM_BREACH, this);

        public void Dispose() =>
            _registration?.Dispose();

        public bool CanStart(in ThreatContext context) =>
            CollectClosed() > 0;

        public IThreatRun Start(in ThreatContext context) {
            if (CollectClosed() == 0)
                return FinishedThreatRun.Failed;

            string pointId = _closed[Random.Range(0, _closed.Count)];
            return _shipConditionService.ServerOpenBreach(pointId) ? FinishedThreatRun.Done : FinishedThreatRun.Failed;
        }

        private int CollectClosed() {
            _closed.Clear();
            if (_shipRunBindingModel.Ship == null)
                return 0;

            foreach (ShipHullDamagePoint point in _shipHullDamagePointRegistry.Items) {
                if (point != null && _shipBreachCondition.IsOpen(point.PointId) == false)
                    _closed.Add(point.PointId);
            }

            return _closed.Count;
        }
    }
}
