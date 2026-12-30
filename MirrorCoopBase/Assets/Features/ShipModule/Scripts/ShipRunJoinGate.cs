using System;
using Features.GameCoreModule.Contracts;
using Features.ShipModule.Scripts.Generated;
using Zenject;

namespace Features.ShipModule.Scripts {
    // Tells the session whether the run lets players in: at any moment on a map that says so, else only
    // while the ship stands at a station (Build).
    public sealed class ShipRunJoinGate : ISessionJoinGate, IInitializable, IDisposable {
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IShipRunBindingModel _shipRunBindingModel;
        private readonly MapJoinModel _mapJoinModel;

        public ShipRunJoinGate(IReadOnlyShipRunModel shipRunModel, IShipRunBindingModel shipRunBindingModel,
            MapJoinModel mapJoinModel) {
            _mapJoinModel = mapJoinModel;
            _shipRunModel = shipRunModel;
            _shipRunBindingModel = shipRunBindingModel;
        }

        public event Action OnWindowChanged;

        public RunJoinWindow Window {
            get {
                if (_mapJoinModel.IsOpen)
                    return RunJoinWindow.AlwaysOpen;

                if (_shipRunBindingModel.Ship == null)
                    return RunJoinWindow.NoRun;

                return _shipRunModel.Phase == ShipRunPhase.Build ? RunJoinWindow.AtStation : RunJoinWindow.InFlight;
            }
        }

        public void Initialize() {
            _mapJoinModel.OnChanged += OnRunChanged;
            _shipRunModel.OnPhaseChanged += OnRunChanged;
            _shipRunModel.OnAvailableChanged += OnRunChanged;
        }

        public void Dispose() {
            _mapJoinModel.OnChanged -= OnRunChanged;
            _shipRunModel.OnPhaseChanged -= OnRunChanged;
            _shipRunModel.OnAvailableChanged -= OnRunChanged;
        }

        private void OnRunChanged() =>
            OnWindowChanged?.Invoke();
    }
}
