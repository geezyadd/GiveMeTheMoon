using System;

namespace Features.ContractModule.Data {
    // One offer on the station's contract board: which contract, what it pays on this run, how many regular points it
    // has and the seed its content is rolled from once taken.
    [Serializable]
    public struct ContractOffer : IEquatable<ContractOffer> {
        public string ContractId;
        public long Reward;
        public int RegularPoiCount;
        public int Seed;

        public ContractOffer(string contractId, long reward, int regularPoiCount, int seed) {
            ContractId = contractId;
            Reward = reward;
            RegularPoiCount = regularPoiCount;
            Seed = seed;
        }

        public bool Equals(ContractOffer other) =>
            ContractId == other.ContractId && Reward == other.Reward && RegularPoiCount == other.RegularPoiCount && Seed == other.Seed;

        public override bool Equals(object obj) =>
            obj is ContractOffer other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(ContractId, Reward, RegularPoiCount, Seed);
    }
}
