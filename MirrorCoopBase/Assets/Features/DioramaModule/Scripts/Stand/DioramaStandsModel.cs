namespace Features.DioramaModule.Stand {
    // What the host wants to see of the tests. Nothing from the start.
    public sealed class DioramaStandsModel {
        public const int NO_GAME = -1;

        // The television with the toy ship to look at.
        public bool IsOn { get; set; }
        // The game of the console's list shown without its cartridge.
        public int Game { get; set; } = NO_GAME;
    }
}
