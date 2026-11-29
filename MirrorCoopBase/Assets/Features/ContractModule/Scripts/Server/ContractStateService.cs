using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Core;

namespace Features.ContractModule.Scripts.Server {
    public sealed class ContractStateService : IContractStateService {
        private const int NO_LOOP = -1;

        private readonly ContractWritersBindingModel _contractWritersBindingModel;
        private readonly IContractOfferService _contractOfferService;

        public ContractStateService(ContractWritersBindingModel contractWritersBindingModel, IContractOfferService contractOfferService) {
            _contractWritersBindingModel = contractWritersBindingModel;
            _contractOfferService = contractOfferService;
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
        }

        public void ServerClearActive() {
            IActiveContractWriter writer = _contractWritersBindingModel.ActiveContractWriter;
            writer.ServerClearPoiStates();
            writer.ServerSetState(default);
        }
    }
}
