using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;

namespace Features.ConstellationSearchModule.Editor.Tests {
    public sealed class FakeSearchWriter : IConstellationSearchWriter {
        public ConstellationSearchState State { get; private set; }

        public void ServerSetState(ConstellationSearchState value) =>
            State = value;
    }
}
