using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: a picked-up hint finishes its open regular point when the point's objective is a hint pickup: the point
    // is Done and the hint count rises. In a constellation chain the next point goes into the field Hinted and everyone
    // is told which constellation to find (its lines show once a player has looked at it: ContractSightingService); without a chain the hint's text is
    // told, and once every regular point is done the crew takes the cards to an observatory (ContractObservatoryService
    // opens the parcel point later) or, without observatories, the parcel point opens. A new objective type adds its own entry here
    // (an event it is done on), not a branch on the type.
    public sealed class ContractPoiProgress : IContractPoiProgress {
        private const string HINT_FOUND_FORMAT = "Hint {0}/{1}: {2}";
        private const string FOLLOW_FORMAT = "Hint {0}/{1}: find {2} in the sky and fly toward it, about {3} m";
        private const string FOLLOW_PARCEL_FORMAT = "Every point is done: find {0} in the sky, the parcel lies toward it, about {1} m";
        private const string PARCEL_OPEN_MESSAGE = "Every point is done: the parcel point is open.";
        private const string TO_OBSERVATORY_MESSAGE = "Every card is found: take them to an observatory.";
        private const float DISTANCE_STEP_METERS = 50f;

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;
        private readonly IContractPoiOpener _contractPoiOpener;
        private readonly IPoiVariantLookup _poiVariantLookup;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IContractConstellations _contractConstellations;
        private readonly IContractSky _contractSky;

        public ContractPoiProgress(IReadOnlyActiveContractModel activeContractModel, IContractStateService contractStateService,
                                   IContractPoiOpener contractPoiOpener, IPoiVariantLookup poiVariantLookup, IContractDefinitionLookup contractDefinitionLookup,
                                   IContractConstellations contractConstellations, IContractSky contractSky) {
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
            _contractPoiOpener = contractPoiOpener;
            _poiVariantLookup = poiVariantLookup;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractConstellations = contractConstellations;
            _contractSky = contractSky;
        }

        public void ServerOnHintPicked(int pointIndex, HintDefinition hint) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            if (pointIndex < 0 || pointIndex >= states.Count)
                return;

            ContractPoiState state = states[pointIndex];
            bool isHintObjective = _poiVariantLookup.TryGetVariant(state.VariantId, out PoiVariantDefinition variant) && variant.Objective is IHintPoolSource;
            if (state.Role != ContractPoiRole.Regular || state.Status != ContractPoiStatus.Open || isHintObjective == false)
                return;

            state.Status = ContractPoiStatus.Done;
            _contractStateService.ServerSetPoiState(pointIndex, state);
            int found = _activeContractModel.HintsFound + 1;
            _contractStateService.ServerSetHintsFound(found);
            _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract);
            if (contract != null && contract.IsConstellationChain)
                LeadToNextPoint(states, pointIndex, found);
            else
                FinishWithoutChain(states, found, hint, contract != null && contract.HasObservatories);
        }

        private void LeadToNextPoint(IReadOnlyList<ContractPoiState> states, int pointIndex, int found) {
            int next = pointIndex + 1;
            if (next >= states.Count || states[next].Status != ContractPoiStatus.Closed)
                return;

            ContractPoiState nextState = states[next];
            _contractPoiOpener.ServerOpen(next, ContractPoiStatus.Hinted);
            // The last constellation's lines go: the new one shows its lines once a player has looked at it.
            _contractSky.ServerHide();

            string name = _contractConstellations.GetDisplayName(nextState.ConstellationId);
            int meters = Mathf.RoundToInt(Vector3.Distance(states[pointIndex].Position, nextState.Position) / DISTANCE_STEP_METERS) * (int)DISTANCE_STEP_METERS;
            string message = nextState.Role == ContractPoiRole.Parcel
                ? string.Format(FOLLOW_PARCEL_FORMAT, name, meters)
                : string.Format(FOLLOW_FORMAT, found, CountRegular(states), name, meters);
            _contractStateService.ServerAnnounce(message);
        }

        private void FinishWithoutChain(IReadOnlyList<ContractPoiState> states, int found, HintDefinition hint, bool hasObservatories) {
            _contractStateService.ServerAnnounce(string.Format(HINT_FOUND_FORMAT, found, CountRegular(states), hint != null ? hint.Text : string.Empty));
            if (AreRegularPointsDone(states) == false)
                return;

            if (hasObservatories) {
                _contractStateService.ServerAnnounce(TO_OBSERVATORY_MESSAGE);
                return;
            }

            _contractPoiOpener.ServerOpenParcelPoint();
            _contractStateService.ServerAnnounce(PARCEL_OPEN_MESSAGE);
        }

        private static bool AreRegularPointsDone(IReadOnlyList<ContractPoiState> states) {
            foreach (ContractPoiState state in states) {
                if (state.Role == ContractPoiRole.Regular && state.Status is not (ContractPoiStatus.Done or ContractPoiStatus.Loaded))
                    return false;
            }

            return true;
        }

        private static int CountRegular(IReadOnlyList<ContractPoiState> states) {
            int count = 0;
            foreach (ContractPoiState state in states) {
                if (state.Role == ContractPoiRole.Regular)
                    count++;
            }

            return count;
        }
    }
}
