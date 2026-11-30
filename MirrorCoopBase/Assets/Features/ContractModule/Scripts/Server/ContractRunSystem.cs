using System;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server: keeps the contracts in step with the run, read from the synced ShipRun model only (the ship module is
    // not touched). In Build the board always holds the offers of the current loop; a landing at the next station
    // settles the active contract; a wreck clears the board and the contract; a run reset (the loop going back) also
    // starts a new run seed. The writers are bound only on the server, so clients never get here.
    public sealed class ContractRunSystem : IInitializable, IDisposable {
        private const int NO_SEED = 0;

        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyContractBoardModel _contractBoardModel;
        private readonly ContractWritersBindingModel _contractWritersBindingModel;
        private readonly IContractStateService _contractStateService;
        private readonly IContractArrivalHandler _contractArrivalHandler;
        private readonly IContractRunSeedSource _contractRunSeedSource;

        private bool _hasSeenRun;
        private ShipRunPhase _lastPhase;
        private int _lastLoopIndex;

        public ContractRunSystem(
            IReadOnlyShipRunModel shipRunModel,
            IReadOnlyContractBoardModel contractBoardModel,
            ContractWritersBindingModel contractWritersBindingModel,
            IContractStateService contractStateService,
            IContractArrivalHandler contractArrivalHandler,
            IContractRunSeedSource contractRunSeedSource) {
            _shipRunModel = shipRunModel;
            _contractBoardModel = contractBoardModel;
            _contractWritersBindingModel = contractWritersBindingModel;
            _contractStateService = contractStateService;
            _contractArrivalHandler = contractArrivalHandler;
            _contractRunSeedSource = contractRunSeedSource;
        }

        public void Initialize() {
            _shipRunModel.OnChanged += OnShipRunChanged;
            _contractWritersBindingModel.OnBindingChanged += OnBindingChanged;
        }

        public void Dispose() {
            _shipRunModel.OnChanged -= OnShipRunChanged;
            _contractWritersBindingModel.OnBindingChanged -= OnBindingChanged;
        }

        private void Evaluate() {
            if (_contractWritersBindingModel.IsBound == false)
                return;

            ShipRunPhase phase = _shipRunModel.Phase;
            int loopIndex = _shipRunModel.LoopIndex;
            if (_hasSeenRun)
                ApplyTransition(phase, loopIndex);

            if (phase == ShipRunPhase.Build && IsBoardStale(loopIndex))
                _contractStateService.ServerMakeOffers(ReadRunSeed(), loopIndex);

            _hasSeenRun = true;
            _lastPhase = phase;
            _lastLoopIndex = loopIndex;
        }

        private void ApplyTransition(ShipRunPhase phase, int loopIndex) {
            if (loopIndex < _lastLoopIndex) {
                ClearAll(NO_SEED);
                return;
            }

            if (phase == ShipRunPhase.Wreck && _lastPhase != ShipRunPhase.Wreck) {
                ClearAll(_contractBoardModel.RunSeed);
                return;
            }

            if (phase == ShipRunPhase.Build && _lastPhase == ShipRunPhase.Landing)
                _contractArrivalHandler.ServerOnArrivedAtStation();

            if (phase == ShipRunPhase.Takeoff && _lastPhase == ShipRunPhase.Build)
                _contractArrivalHandler.ServerOnLeftStation(loopIndex);
        }

        private void ClearAll(int runSeed) {
            _contractStateService.ServerClearActive();
            _contractStateService.ServerClearBoard(runSeed);
        }

        private bool IsBoardStale(int loopIndex) =>
            _contractBoardModel.Offers.Count == 0 || _contractBoardModel.LoopIndex != loopIndex;

        private int ReadRunSeed() =>
            _contractBoardModel.RunSeed != NO_SEED ? _contractBoardModel.RunSeed : _contractRunSeedSource.CreateRunSeed();

        private void OnShipRunChanged() =>
            Evaluate();

        private void OnBindingChanged() {
            _hasSeenRun = false;
            Evaluate();
        }
    }
}
