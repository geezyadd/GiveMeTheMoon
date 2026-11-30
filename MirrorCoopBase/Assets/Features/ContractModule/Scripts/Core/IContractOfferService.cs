using System.Collections.Generic;
using Features.ContractModule.Data;

namespace Features.ContractModule.Scripts.Core {
    public interface IContractOfferService {
        // The board's offers for one station visit; the same run seed and loop index always give the same offers.
        public List<ContractOffer> CreateOffers(int runSeed, int loopIndex);
    }
}
