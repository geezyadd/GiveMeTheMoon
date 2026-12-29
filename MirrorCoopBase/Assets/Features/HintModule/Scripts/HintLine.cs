namespace Features.HintModule {
    // One shown hint; an empty key = no button to press.
    public readonly struct HintLine {
        public string Text { get; }
        public string Key { get; }
        public HintSpot Spot { get; }

        public HintLine(string text, string key, HintSpot spot = HintSpot.Corner) {
            Text = text;
            Key = key;
            Spot = spot;
        }
    }
}
