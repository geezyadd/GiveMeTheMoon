using System;

namespace Features.DirectorModule.Contracts {
    // A module registers its sensor here and disposes the handle when it goes away.
    public interface IDirectorSensorRegistry {
        public IDisposable Register(IDirectorSensor sensor);
    }
}
