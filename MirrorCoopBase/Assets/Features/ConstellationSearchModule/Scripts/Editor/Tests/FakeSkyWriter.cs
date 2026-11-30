using Features.ConstellationModule.Data;
using Features.ConstellationModule.Data.Generated;

namespace Features.ConstellationSearchModule.Editor.Tests {
    public sealed class FakeSkyWriter : IConstellationSkyWriter {
        public ConstellationSkyState State { get; private set; }

        public void ServerSetState(ConstellationSkyState value) =>
            State = value;
    }
}
