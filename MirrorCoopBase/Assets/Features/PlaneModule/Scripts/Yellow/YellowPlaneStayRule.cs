namespace Features.PlaneModule.Yellow {
    // Whether the yellow plane leaves its circle around the island, by who is there. It waits for the cartridge to be taken, then for
    // the players on the island to get onto it, but not for long once one has.
    public static class YellowPlaneStayRule {
        // near: the living players at the island, those on the plane too; aboard: those on it. Null: it stays.
        public static float? SecondsToLeave(int near, int aboard, bool isCartridgeOnIsland, YellowPlaneSettings settings) {
            if (near == 0)
                return settings.EmptyWaitSeconds;
            if (isCartridgeOnIsland || aboard == 0)
                return null;

            return aboard == near ? 0f : settings.OthersWaitSeconds;
        }
    }
}
