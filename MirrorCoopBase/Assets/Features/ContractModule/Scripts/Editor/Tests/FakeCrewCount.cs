using Features.ContractModule.Scripts.Server;

namespace Features.ContractModule.Editor.Tests {
    // The live players as a test sets them.
    public sealed class FakeCrewCount : IContractCrewCount {
        public int ServerAlivePlayers { get; set; } = 1;
    }
}
