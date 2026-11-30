using System;
using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;

namespace Features.ContractModule.Editor.Tests {
    // The board's synced model and its server writer in one, as the host sees them: a write shows at once.
    public sealed class FakeContractBoard : IReadOnlyContractBoardModel, IContractBoardWriter {
        private readonly List<ContractOffer> _offers = new();

        public int RunSeed { get; private set; }
        public int LoopIndex { get; private set; } = -1;
        public IReadOnlyList<ContractOffer> Offers => _offers;
        public bool IsAvailable => true;
        public int MakeCount { get; private set; }

        public event Action OnChanged;
        public event Action OnRunSeedChanged { add { } remove { } }
        public event Action OnLoopIndexChanged { add { } remove { } }
        public event Action<int, ContractOffer> OnOffersAdded { add { } remove { } }
        public event Action<int, ContractOffer> OnOffersRemoved { add { } remove { } }
        public event Action<int, ContractOffer> OnOffersSet { add { } remove { } }
        public event Action OnOffersCleared { add { } remove { } }
        public event Action OnOffersChanged { add { } remove { } }
        public event Action OnAvailableChanged { add { } remove { } }

        public void ServerSetState(ContractBoardState value) {
            RunSeed = value.RunSeed;
            LoopIndex = value.LoopIndex;
            if (value.LoopIndex >= 0)
                MakeCount += 1;

            OnChanged?.Invoke();
        }

        public void ServerAddOffers(ContractOffer value) {
            _offers.Add(value);
            OnChanged?.Invoke();
        }

        public void ServerClearOffers() {
            _offers.Clear();
            OnChanged?.Invoke();
        }
    }
}
