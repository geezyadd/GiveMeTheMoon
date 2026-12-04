using System;
using Features.DirectorModule.Contracts;
using Features.ShipModule.Scripts.Generated;
using Zenject;

namespace Features.DirectorModule.Scripts.Sensors {
    // Server: the run's loop and the ship's condition and speed, for the director.
    public sealed class ShipDirectorSensor : IDirectorSensor, IInitializable, IDisposable {
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyShipStatsModel _shipStatsModel;
        private readonly IReadOnlyShipConditionModel _shipConditionModel;
        private readonly IDirectorSensorRegistry _directorSensorRegistry;
        private IDisposable _registration;

        public ShipDirectorSensor(IReadOnlyShipRunModel shipRunModel, IReadOnlyShipStatsModel shipStatsModel,
                                  IReadOnlyShipConditionModel shipConditionModel, IDirectorSensorRegistry directorSensorRegistry) {
            _shipRunModel = shipRunModel;
            _shipStatsModel = shipStatsModel;
            _shipConditionModel = shipConditionModel;
            _directorSensorRegistry = directorSensorRegistry;
        }

        public void Initialize() =>
            _registration = _directorSensorRegistry.Register(this);

        public void Dispose() =>
            _registration?.Dispose();

        public void Sample(IDirectorSignalWriter writer) {
            if (_shipRunModel.IsAvailable)
                writer.Add(DirectorSignalIds.LOOP_INDEX, _shipRunModel.LoopIndex);

            if (_shipStatsModel.IsAvailable) {
                writer.Add(DirectorSignalIds.SHIP_SPEED, _shipStatsModel.FlightSpeed);
                if (_shipStatsModel.HullMax > 0f)
                    writer.Add(DirectorSignalIds.HULL_SHARE, _shipStatsModel.Hull / _shipStatsModel.HullMax);
            }

            if (_shipConditionModel.IsAvailable) {
                writer.Add(DirectorSignalIds.BROKEN_MODULES, _shipConditionModel.BrokenSockets.Count);
                writer.Add(DirectorSignalIds.OPEN_BREACHES, _shipConditionModel.OpenBreaches.Count);
            }
        }
    }
}
