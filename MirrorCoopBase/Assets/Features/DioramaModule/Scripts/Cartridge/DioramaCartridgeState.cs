namespace Features.DioramaModule.Cartridge {
    // How far a cartridge has come, as a saved run keeps it: the numbers must stay.
    public enum DioramaCartridgeState {
        NotOffered = 0,
        OnIsland = 1,
        // Somebody has taken it: it waits at the shop when the run goes on.
        Taken = 2,
        Spent = 3
    }
}
