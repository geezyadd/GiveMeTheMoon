namespace Features.ConstellationModule.Data {
    // Reserved values of the synced sky's constellation id besides the catalog ids: no catalog id may take them.
    public static class ConstellationSkyIds {
        public const string ALL_CONSTELLATIONS = "*";
        // Every catalog constellation's stars, without their lines.
        public const string ALL_STARS = "*stars";
    }
}
