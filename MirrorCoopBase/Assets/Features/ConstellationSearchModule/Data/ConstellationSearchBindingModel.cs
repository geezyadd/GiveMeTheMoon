namespace Features.ConstellationSearchModule.Data {
    // The search's synced model writer on the server; unbound on a pure client and in a map without the search bridge.
    public sealed class ConstellationSearchBindingModel {
        public IConstellationSearchWriter Writer { get; private set; }
        public bool IsBound => Writer != null;

        public void Bind(IConstellationSearchWriter writer) =>
            Writer = writer;

        public void Clear(IConstellationSearchWriter writer) {
            if (Writer != writer)
                return;

            Writer = null;
        }
    }
}
