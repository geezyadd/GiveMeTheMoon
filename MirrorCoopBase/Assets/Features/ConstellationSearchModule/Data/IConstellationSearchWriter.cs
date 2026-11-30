using Features.ConstellationSearchModule.Data.Generated;

namespace Features.ConstellationSearchModule.Data {
    // The server's side of the search's synced model: the state it holds now and the one write that changes it.
    public interface IConstellationSearchWriter {
        public ConstellationSearchState State { get; }

        public void ServerSetState(ConstellationSearchState value);
    }
}
