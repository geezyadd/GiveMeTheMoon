namespace Features.StarTelevisionModule.Search {
    // One constellation the crew has to find.
    public struct StarSearchEntry {
        public const double NOT_FOUND = -1d;

        public string ConstellationId;
        // Server time.
        public double FoundAt;
        // The net id of the player who found it.
        public uint FoundBy;

        public bool IsFound => FoundAt >= 0d;

        public StarSearchEntry(string constellationId) {
            ConstellationId = constellationId;
            FoundAt = NOT_FOUND;
            FoundBy = 0;
        }
    }
}
