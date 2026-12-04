using System.Collections.Generic;
using Features.DirectorModule.Contracts;
using Features.DirectorModule.Data;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Core {
    // Asks every sensor, then works out the crew's damage per second from the weapons and who can fire them, and adds
    // the run's tension.
    public sealed class DirectorSampler {
        private readonly DirectorSensorRegistry _directorSensorRegistry;
        private readonly DirectorSignals _directorSignals;
        private readonly TensionModel _tensionModel;
        private readonly List<float> _buffer = new();

        public DirectorSampler(DirectorSensorRegistry directorSensorRegistry, DirectorSignals directorSignals, TensionModel tensionModel) {
            _directorSensorRegistry = directorSensorRegistry;
            _directorSignals = directorSignals;
            _tensionModel = tensionModel;
        }

        public void Sample() {
            _directorSignals.Clear();
            IReadOnlyList<IDirectorSensor> sensors = _directorSensorRegistry.Sensors;
            for (int i = 0; i < sensors.Count; i++)
                sensors[i].Sample(_directorSignals);

            int living = Mathf.RoundToInt(_directorSignals.Read(DirectorSignalIds.LIVING_PLAYERS));
            int overboard = Mathf.RoundToInt(_directorSignals.Read(DirectorSignalIds.OVERBOARD_PLAYERS));
            int shooters = Mathf.Max(0, living - overboard);
            _directorSignals.Set(DirectorSignalIds.CREW_DAMAGE_PER_SECOND, CrewFirepowerRule.Calculate(_directorSignals.Weapons, shooters, _buffer));
            _directorSignals.Set(DirectorSignalIds.SHOOTERS, Mathf.Max(1, shooters));
            _directorSignals.Set(DirectorSignalIds.TENSION, _tensionModel.Tension);
        }
    }
}
