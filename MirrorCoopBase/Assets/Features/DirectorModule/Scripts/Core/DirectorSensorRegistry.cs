using System;
using System.Collections.Generic;
using Features.DirectorModule.Contracts;

namespace Features.DirectorModule.Scripts.Core {
    public sealed class DirectorSensorRegistry : IDirectorSensorRegistry {
        private readonly List<IDirectorSensor> _sensors = new();

        public IReadOnlyList<IDirectorSensor> Sensors => _sensors;

        public IDisposable Register(IDirectorSensor sensor) {
            _sensors.Add(sensor);
            return new RegistryHandle(() => _sensors.Remove(sensor));
        }
    }
}
