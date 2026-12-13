namespace Features.DirectorModule.Contracts {
    // The ids of the signals the shipped sensors report; the director's conditions and budget modifiers name them.
    public static class DirectorSignalIds {
        public const string LOOP_INDEX = "loop_index";
        public const string HULL_SHARE = "hull_share";
        public const string BROKEN_MODULES = "broken_modules";
        public const string OPEN_BREACHES = "open_breaches";
        public const string SHIP_SPEED = "ship_speed";
        public const string LIVING_PLAYERS = "living_players";
        public const string OVERBOARD_PLAYERS = "overboard_players";
        // Living players at a contract's point of interest, on its islands or on the ship over it (ContractModule).
        public const string PLAYERS_AT_POI = "players_at_poi";
        // 1 while the active contract's parcel is on board (ContractModule), so the crew flies it to the station.
        public const string PARCEL_ON_BOARD = "parcel_on_board";
        // Worked out by the director: living players on board (they can fire), at least 1.
        public const string SHOOTERS = "shooters";
        // Worked out by the director from the reported weapons and the living players on board.
        public const string CREW_DAMAGE_PER_SECOND = "crew_damage_per_second";
        // Worked out by the director: the run's tension, 0..1.
        public const string TENSION = "tension";
    }
}
