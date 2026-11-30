using System.Collections.Generic;
using Features.ContractModule.Data;

namespace Features.ContractModule.Scripts.Core {
    // How far the crew is with the cards of the active contract's regular points: a loaded one was found too.
    public readonly struct ContractCardCount {
        public int Total { get; }
        public int Found { get; }
        public int Loaded { get; }

        public bool IsEveryCardFound => Found == Total;
        public bool IsEveryCardLoaded => Total > 0 && Loaded == Total;

        private ContractCardCount(int total, int found, int loaded) {
            Total = total;
            Found = found;
            Loaded = loaded;
        }

        public static ContractCardCount Of(IReadOnlyList<ContractPoiState> states) {
            int total = 0;
            int found = 0;
            int loaded = 0;
            for (int i = 0; i < states.Count; i++) {
                if (states[i].Role != ContractPoiRole.Regular)
                    continue;

                total++;
                found += states[i].Status is ContractPoiStatus.Done or ContractPoiStatus.Loaded ? 1 : 0;
                loaded += states[i].Status == ContractPoiStatus.Loaded ? 1 : 0;
            }

            return new ContractCardCount(total, found, loaded);
        }
    }
}
