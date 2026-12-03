using System;
using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;
using Features.GameCoreModule.Contracts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Features.ShipModule.Scripts.Hull;
using Zenject;

namespace Features.DirectorModule.Scripts.Systems {
    // Server: a hit on the hull while the ship cruises raises the crew's tension by the share of the max hull it took
    // (after armor) times the configuration's TensionPerHullShare.
    public sealed class HullDamageTensionSystem : IInitializable, IDisposable {
        private readonly IShipHullEvents _shipHullEvents;
        private readonly IShipHullDamageRule _shipHullDamageRule;
        private readonly IReadOnlyShipStatsModel _shipStatsModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly DirectorConfiguration _directorConfiguration;
        private readonly TensionModel _tensionModel;

        public HullDamageTensionSystem(
            IShipHullEvents shipHullEvents,
            IShipHullDamageRule shipHullDamageRule,
            IReadOnlyShipStatsModel shipStatsModel,
            IReadOnlyShipRunModel shipRunModel,
            DirectorConfiguration directorConfiguration,
            TensionModel tensionModel) {
            _shipHullEvents = shipHullEvents;
            _shipHullDamageRule = shipHullDamageRule;
            _shipStatsModel = shipStatsModel;
            _shipRunModel = shipRunModel;
            _directorConfiguration = directorConfiguration;
            _tensionModel = tensionModel;
        }

        public void Initialize() =>
            _shipHullEvents.OnDamaged += OnHullDamaged;

        public void Dispose() =>
            _shipHullEvents.OnDamaged -= OnHullDamaged;

        private void OnHullDamaged(ShipDamage damage, float hullAfter) {
            if (IsCruising() == false || _shipStatsModel.IsAvailable == false || _shipStatsModel.HullMax <= 0f)
                return;

            float dealt = _shipHullDamageRule.CalculateDealtDamage(damage.Amount, _shipStatsModel.Armor);
            if (dealt <= 0f)
                return;

            _tensionModel.Add(dealt / _shipStatsModel.HullMax * _directorConfiguration.TensionPerHullShare);
        }

        private bool IsCruising() =>
            _directorConfiguration.IsEnabled && _shipRunModel.IsAvailable && _shipRunModel.Phase == ShipRunPhase.Cruise;
    }
}
