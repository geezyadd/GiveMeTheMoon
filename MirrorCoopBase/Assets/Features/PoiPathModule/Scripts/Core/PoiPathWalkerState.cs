namespace Features.PoiPathModule.Core {
    // What the server remembers of one player on a path: whether their walk from the start still counts (the mark),
    // the last section they stood on with their feet, and how long they have been out of the path's zone.
    public readonly struct PoiPathWalkerState {
        public bool HasMark { get; }
        public int Section { get; }
        public float OutsideSeconds { get; }

        public PoiPathWalkerState(bool hasMark, int section, float outsideSeconds) {
            HasMark = hasMark;
            Section = section;
            OutsideSeconds = outsideSeconds;
        }

        public static PoiPathWalkerState Unmarked =>
            new(false, PoiPathSections.OUTSIDE, 0f);
    }
}
