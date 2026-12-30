namespace Features.CompassModule {
    // A target as it stands on the compass line.
    public readonly struct CompassMark {
        public readonly CompassMarkKind Kind;
        // -1 the line's left end, 0 straight ahead, 1 the right end.
        public readonly float Place;
        // Farther to the side than the line reaches: it waits at the end that is the shorter way to turn.
        public readonly bool IsAtEnd;
        public readonly int Meters;
        public readonly CompassHeight Height;

        public CompassMark(CompassMarkKind kind, float place, bool isAtEnd, int meters, CompassHeight height) {
            Kind = kind;
            Place = place;
            IsAtEnd = isAtEnd;
            Meters = meters;
            Height = height;
        }
    }
}
