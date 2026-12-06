using System;
using System.Collections.Generic;
using Features.ContractModule.Data.Generated;
using Features.MvpModule;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;

namespace Features.ContractModule.Scripts.UI.Tasks {
    // Every player's task bar from the synced ship, run and contract models; rebuilt whenever one of them changes.
    public sealed class CrewTaskBarPresenter : PresenterBehaviour<CrewTaskBarViewBase> {
        private readonly IReadOnlyShipStatsModel _shipStatsModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IReadOnlyShipSocketsModel _shipSocketsModel;
        private readonly IReadOnlyShipConditionModel _shipConditionModel;
        private readonly IShipClientBindingModel _shipClientBindingModel;
        private readonly ModuleCatalog _moduleCatalog;
        private readonly ShipRunConfig _shipRunConfig;
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractProgressText _contractProgressText;
        private readonly ICrewTaskRule _crewTaskRule;
        private readonly CrewTaskState _state = new CrewTaskState();
        private readonly List<string> _brokenSocketIds = new List<string>();
        private readonly List<CrewTask> _tasks = new List<CrewTask>();

        public CrewTaskBarPresenter(
            IReadOnlyShipStatsModel shipStatsModel,
            IReadOnlyShipRunModel shipRunModel,
            IReadOnlyShipSocketsModel shipSocketsModel,
            IReadOnlyShipConditionModel shipConditionModel,
            IShipClientBindingModel shipClientBindingModel,
            ModuleCatalog moduleCatalog,
            ShipRunConfig shipRunConfig,
            IReadOnlyActiveContractModel activeContractModel,
            IContractProgressText contractProgressText,
            ICrewTaskRule crewTaskRule) {
            _shipStatsModel = shipStatsModel;
            _shipRunModel = shipRunModel;
            _shipSocketsModel = shipSocketsModel;
            _shipConditionModel = shipConditionModel;
            _shipClientBindingModel = shipClientBindingModel;
            _moduleCatalog = moduleCatalog;
            _shipRunConfig = shipRunConfig;
            _activeContractModel = activeContractModel;
            _contractProgressText = contractProgressText;
            _crewTaskRule = crewTaskRule;
        }

        protected override void OnViewSet() {
            _shipStatsModel.OnAvailableChanged += Refresh;
            _shipStatsModel.OnHullMaxChanged += Refresh;
            _shipRunModel.OnPhaseChanged += Refresh;
            _shipRunModel.OnLoopIndexChanged += Refresh;
            _shipRunModel.OnLaunchLockedChanged += Refresh;
            _shipRunModel.OnAvailableChanged += Refresh;
            _shipSocketsModel.OnStatesChanged += Refresh;
            _shipSocketsModel.OnAvailableChanged += Refresh;
            _shipConditionModel.OnChanged += Refresh;
            _shipConditionModel.OnAvailableChanged += Refresh;
            _shipClientBindingModel.OnChanged += Refresh;
            _activeContractModel.OnChanged += Refresh;
            Refresh();
        }

        protected override void OnDisposed() {
            _shipStatsModel.OnAvailableChanged -= Refresh;
            _shipStatsModel.OnHullMaxChanged -= Refresh;
            _shipRunModel.OnPhaseChanged -= Refresh;
            _shipRunModel.OnLoopIndexChanged -= Refresh;
            _shipRunModel.OnLaunchLockedChanged -= Refresh;
            _shipRunModel.OnAvailableChanged -= Refresh;
            _shipSocketsModel.OnStatesChanged -= Refresh;
            _shipSocketsModel.OnAvailableChanged -= Refresh;
            _shipConditionModel.OnChanged -= Refresh;
            _shipConditionModel.OnAvailableChanged -= Refresh;
            _shipClientBindingModel.OnChanged -= Refresh;
            _activeContractModel.OnChanged -= Refresh;
        }

        private void Refresh() {
            ShipBase ship = _shipClientBindingModel.Ship;
            // The bridge clears the stats to zeros when the ship goes away (the lobby): no ship, no tasks.
            _state.HasShip = ship != null && _shipStatsModel.IsAvailable && _shipStatsModel.HullMax > 0f && _shipRunModel.IsAvailable;
            if (_state.HasShip) {
                _state.Phase = _shipRunModel.Phase;
                _state.IsRouteEnded = _shipRunModel.LaunchLocked;
                _state.RouteStations = _shipRunConfig.MaxLoops;
                // The loop index counts the stations reached after the start, so the ship flies to the next one.
                _state.StationNumber = _shipRunModel.LoopIndex + 1;
                CountEngines(ship);
                ReadInstalledTypes();
                ReadBroken();
                _state.OpenBreaches = _shipConditionModel.IsAvailable ? _shipConditionModel.OpenBreaches.Count : 0;
                _state.IsContractTaken = _activeContractModel.IsAvailable && string.IsNullOrEmpty(_activeContractModel.ContractId) == false;
                _state.ContractStep = _contractProgressText.Describe();
            }

            _crewTaskRule.Collect(_state, _tasks);
            View.SetTasks(_tasks);
        }

        // The sockets the ship needs filled to take off (the engines) come from the ship; their state from the model.
        private void CountEngines(ShipBase ship) {
            _state.RequiredEngines = 0;
            _state.InstalledEngines = 0;
            foreach (ShipSocket socket in ship.Sockets) {
                if (socket == null || socket.RequiredForLaunch == false)
                    continue;

                _state.RequiredEngines++;
                if (IsOccupied(socket.SocketId))
                    _state.InstalledEngines++;
            }
        }

        private void ReadInstalledTypes() {
            _state.HasHelm = false;
            _state.HasRadar = false;
            if (_shipSocketsModel.IsAvailable == false)
                return;

            foreach (KeyValuePair<string, ShipSocketState> pair in _shipSocketsModel.States) {
                if (pair.Value.Occupied == false || _moduleCatalog.TryGet(pair.Value.ModuleId, out ModuleDefinition module) == false)
                    continue;

                _state.HasHelm |= module.SlotType == ShipModuleType.Control;
                _state.HasRadar |= module.SlotType == ShipModuleType.Radar;
            }
        }

        // Sorted by socket id, so a broken module keeps its line whatever order the sync delivers.
        private void ReadBroken() {
            _state.BrokenModules.Clear();
            if (_shipConditionModel.IsAvailable == false || _shipSocketsModel.IsAvailable == false)
                return;

            _brokenSocketIds.Clear();
            _brokenSocketIds.AddRange(_shipConditionModel.BrokenSockets);
            _brokenSocketIds.Sort(StringComparer.Ordinal);
            foreach (string socketId in _brokenSocketIds) {
                if (_shipSocketsModel.States.TryGetValue(socketId, out ShipSocketState socketState) == false || socketState.Occupied == false)
                    continue;
                if (_moduleCatalog.TryGet(socketState.ModuleId, out ModuleDefinition module))
                    _state.BrokenModules.Add(module.DisplayName.ToLowerInvariant());
            }
        }

        private bool IsOccupied(string socketId) =>
            _shipSocketsModel.IsAvailable && _shipSocketsModel.States.TryGetValue(socketId, out ShipSocketState state) && state.Occupied;
    }
}
