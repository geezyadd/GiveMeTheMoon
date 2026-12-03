using System;
using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;

namespace Features.ContractModule.Scripts.Server {
    // A crew with nobody alive (all waiting to be bought back) plans as one player, so a contract always has its points.
    public sealed class ContractStateService : IContractStateService {
        private const int NO_LOOP = -1;
        private const int FEWEST_PLANNED_PLAYERS = 1;

        private readonly ContractWritersBindingModel _contractWritersBindingModel;
        private readonly IContractOfferService _contractOfferService;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IContractPoiPlanner _contractPoiPlanner;
        private readonly IContractFieldRequestWriter _contractFieldRequestWriter;
        private readonly IContractCrewCount _contractCrewCount;

        public ContractStateService(ContractWritersBindingModel contractWritersBindingModel, IContractOfferService contractOfferService,
                                    IContractDefinitionLookup contractDefinitionLookup, IContractPoiPlanner contractPoiPlanner,
                                    IContractFieldRequestWriter contractFieldRequestWriter, IContractCrewCount contractCrewCount) {
            _contractWritersBindingModel = contractWritersBindingModel;
            _contractOfferService = contractOfferService;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractPoiPlanner = contractPoiPlanner;
            _contractFieldRequestWriter = contractFieldRequestWriter;
            _contractCrewCount = contractCrewCount;
        }

        public void ServerMakeOffers(int runSeed, int loopIndex) {
            IContractBoardWriter writer = _contractWritersBindingModel.BoardWriter;
            List<ContractOffer> offers = _contractOfferService.CreateOffers(runSeed, loopIndex);
            writer.ServerClearOffers();
            writer.ServerSetState(new ContractBoardState { RunSeed = runSeed, LoopIndex = loopIndex });
            for (int i = 0; i < offers.Count; i++)
                writer.ServerAddOffers(offers[i]);
        }

        public void ServerClearBoard(int runSeed) {
            IContractBoardWriter writer = _contractWritersBindingModel.BoardWriter;
            writer.ServerClearOffers();
            writer.ServerSetState(new ContractBoardState { RunSeed = runSeed, LoopIndex = NO_LOOP });
        }

        public void ServerActivate(ContractOffer offer, int loopIndex) {
            IActiveContractWriter writer = _contractWritersBindingModel.ActiveContractWriter;
            writer.ServerClearPoiStates();
            writer.ServerSetState(new ActiveContractState {
                ContractId = offer.ContractId,
                Reward = offer.Reward,
                Seed = offer.Seed,
                LoopIndex = loopIndex,
                RegularPoiCount = offer.RegularPoiCount,
                ParcelState = ContractParcelState.NotTaken,
                HintsFound = 0
            });

            ServerPlanPoints(offer.ContractId, offer.Seed, offer.RegularPoiCount, loopIndex, _contractCrewCount.ServerAlivePlayers);
        }

        public void ServerPlanPoints(string contractId, int seed, int regularPoiCount, int loopIndex, int alivePlayers) {
            IActiveContractWriter writer = _contractWritersBindingModel.ActiveContractWriter;
            _contractDefinitionLookup.TryGetContract(contractId, out ContractDefinition contract);
            PoiMixingConditions conditions = new(Math.Max(alivePlayers, FEWEST_PLANNED_PLAYERS), loopIndex);
            List<ContractPoiState> points = PlanPoints(contract, seed, regularPoiCount, conditions);
            writer.ServerClearPoiStates();
            foreach (ContractPoiState point in points)
                writer.ServerAddPoiStates(point);

            _contractFieldRequestWriter.Write(points, contract);
        }

        public void ServerClearActive() {
            IActiveContractWriter writer = _contractWritersBindingModel.ActiveContractWriter;
            writer.ServerClearPoiStates();
            writer.ServerSetState(default);
            _contractFieldRequestWriter.Write(Array.Empty<ContractPoiState>(), null);
        }

        public void ServerSetPoiState(int index, ContractPoiState state) =>
            _contractWritersBindingModel.ActiveContractWriter.ServerSetPoiStates(index, state);

        public void ServerSetHintsFound(int hintsFound) =>
            _contractWritersBindingModel.ActiveContractWriter.ServerSetHintsFound(hintsFound);

        public void ServerSetParcelState(ContractParcelState parcelState) =>
            _contractWritersBindingModel.ActiveContractWriter.ServerSetParcelState(parcelState);

        public void ServerAnnounce(string message) =>
            _contractWritersBindingModel.ActiveContractWriter.ServerAnnounce(message);

        // A contract id the catalog does not know plans no points (the validator keeps the shipped catalog whole).
        private List<ContractPoiState> PlanPoints(ContractDefinition contract, int seed, int regularPoiCount, PoiMixingConditions conditions) =>
            contract != null ? _contractPoiPlanner.Plan(contract, seed, regularPoiCount, conditions) : new List<ContractPoiState>();
    }
}
