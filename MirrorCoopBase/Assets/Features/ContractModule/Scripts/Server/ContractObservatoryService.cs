using System;
using System.Collections.Generic;
using Features.ConstellationSearchModule.Scripts.Course;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.FlightFieldModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server: the cards loaded at the observatories (all of them count together, so they may be split) and, once every
    // regular point's card is in, the course over their constellations at the telescopes. The course's end makes the
    // observatories done and opens the parcel point; the end of the field stops a course still running.
    public sealed class ContractObservatoryService : IContractObservatoryService, IFieldPoiListener, IInitializable, IDisposable {
        private const string LOADED_FORMAT = "Card {0}/{1} is loaded.";
        private const string SEARCH_MESSAGE = "Every card is loaded: find the constellations through the telescopes.";
        private const string PARCEL_OPEN_MESSAGE = "Every constellation is found: the parcel point is open.";
        private const string NO_SEARCH_MESSAGE = "[Contract] The constellation search could not start at the observatory.";

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IContractPoiOpener _contractPoiOpener;
        private readonly IConstellationCourseService _constellationCourseService;
        private readonly List<string> _constellationIds = new();

        private bool _isSearching;

        public ContractObservatoryService(IReadOnlyActiveContractModel activeContractModel, IContractStateService contractStateService,
                                          IContractDefinitionLookup contractDefinitionLookup, IContractPoiOpener contractPoiOpener,
                                          IConstellationCourseService constellationCourseService) {
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractPoiOpener = contractPoiOpener;
            _constellationCourseService = constellationCourseService;
        }

        public void Initialize() =>
            _constellationCourseService.OnServerCompleted += OnCourseCompleted;

        public void Dispose() =>
            _constellationCourseService.OnServerCompleted -= OnCourseCompleted;

        public bool ServerTryLoadCard(int pointIndex) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            if (pointIndex < 0 || pointIndex >= states.Count || HasObservatories() == false)
                return false;

            ContractPoiState state = states[pointIndex];
            if (state.Role != ContractPoiRole.Regular || state.Status != ContractPoiStatus.Done)
                return false;

            state.Status = ContractPoiStatus.Loaded;
            _contractStateService.ServerSetPoiState(pointIndex, state);
            ContractCardCount count = ContractCardCount.Of(_activeContractModel.PoiStates);
            if (count.IsEveryCardLoaded)
                StartSearch();
            else
                _contractStateService.ServerAnnounce(string.Format(LOADED_FORMAT, count.Loaded, count.Total));

            return true;
        }

        public void ServerOnPointsPlaced(IReadOnlyList<FieldPoiPlaced> points) =>
            StopSearch();

        public void ServerOnFieldCleared() =>
            StopSearch();

        private void StartSearch() {
            _constellationIds.Clear();
            foreach (ContractPoiState state in _activeContractModel.PoiStates) {
                if (state.Role == ContractPoiRole.Regular)
                    _constellationIds.Add(state.ConstellationId);
            }

            _isSearching = _constellationCourseService.ServerStart(_constellationIds);
            if (_isSearching)
                _contractStateService.ServerAnnounce(SEARCH_MESSAGE);
            else
                Debug.LogError(NO_SEARCH_MESSAGE);
        }

        private void StopSearch() {
            if (_isSearching == false)
                return;

            _isSearching = false;
            _constellationCourseService.ServerStop();
        }

        private void OnCourseCompleted() {
            if (_isSearching == false)
                return;

            _isSearching = false;
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                ContractPoiState state = states[i];
                if (state.Role != ContractPoiRole.Observatory)
                    continue;

                state.Status = ContractPoiStatus.Done;
                _contractStateService.ServerSetPoiState(i, state);
            }

            _contractPoiOpener.ServerOpenParcelPoint();
            _contractStateService.ServerAnnounce(PARCEL_OPEN_MESSAGE);
        }

        private bool HasObservatories() =>
            _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract) && contract.HasObservatories;
    }
}
