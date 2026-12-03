using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;

namespace Features.PoiFakeCardsModule {
    // The constellations of the active contract's regular points: the riddle may not make one of them its answer, or two
    // cards would name the same one. This point's own planned constellation is among them; it is never put on a card.
    public sealed class PoiFakeCardsTakenConstellations : IPoiFakeCardsTakenConstellations {
        private readonly IReadOnlyActiveContractModel _activeContractModel;

        public PoiFakeCardsTakenConstellations(IReadOnlyActiveContractModel activeContractModel) =>
            _activeContractModel = activeContractModel;

        public void Collect(List<string> results) {
            results.Clear();
            if (_activeContractModel.IsAvailable == false)
                return;

            foreach (ContractPoiState state in _activeContractModel.PoiStates) {
                if (state.Role == ContractPoiRole.Regular && string.IsNullOrEmpty(state.ConstellationId) == false)
                    results.Add(state.ConstellationId);
            }
        }
    }
}
