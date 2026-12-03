namespace Features.PoiFakeCardsModule.Core {
    // Whom the riddle's constellation is taken from and whom it is shown to after a server step (0: nobody).
    public readonly struct PoiFakeCardsSkyChange {
        public uint HideFrom { get; }
        public uint ShowTo { get; }

        public PoiFakeCardsSkyChange(uint hideFrom, uint showTo) {
            HideFrom = hideFrom;
            ShowTo = showTo;
        }
    }
}
