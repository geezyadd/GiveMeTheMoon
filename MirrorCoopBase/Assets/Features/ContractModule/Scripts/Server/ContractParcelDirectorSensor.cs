using System;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.DirectorModule.Contracts;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server: tells the director whether the active contract's parcel is on board (1) or not (0); the director runs only
    // in cruise, so 1 means the crew is flying the parcel to the station. Cards that hunt the parcel weigh more then.
    public sealed class ContractParcelDirectorSensor : IDirectorSensor, IInitializable, IDisposable {
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IDirectorSensorRegistry _directorSensorRegistry;
        private IDisposable _registration;

        public ContractParcelDirectorSensor(IReadOnlyActiveContractModel activeContractModel, IDirectorSensorRegistry directorSensorRegistry) {
            _activeContractModel = activeContractModel;
            _directorSensorRegistry = directorSensorRegistry;
        }

        public void Initialize() =>
            _registration = _directorSensorRegistry.Register(this);

        public void Dispose() =>
            _registration?.Dispose();

        public void Sample(IDirectorSignalWriter writer) =>
            writer.Add(DirectorSignalIds.PARCEL_ON_BOARD, IsParcelOnBoard() ? 1f : 0f);

        private bool IsParcelOnBoard() =>
            _activeContractModel.IsAvailable && _activeContractModel.ParcelState == ContractParcelState.OnBoard;
    }
}
