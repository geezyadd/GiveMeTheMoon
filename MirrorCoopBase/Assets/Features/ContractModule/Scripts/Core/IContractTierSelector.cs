using Features.ContractModule.Scripts.Configurations;

namespace Features.ContractModule.Scripts.Core {
    public interface IContractTierSelector {
        // The tier with the largest MinLoopIndex not above the loop index; false when no tier starts that early.
        public bool TrySelectTier(int loopIndex, out ContractTierDefinition tier);
    }
}
