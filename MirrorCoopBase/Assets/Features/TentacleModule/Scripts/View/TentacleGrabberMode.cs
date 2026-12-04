namespace Features.TentacleModule.Scripts.View {
    // What a grabber does with a caught player.
    public enum TentacleGrabberMode {
        // The lobby stand's: lifts the player, swings and throws them onto a point, then sinks away.
        Throw = 0,
        // The game's: lifts the player and keeps them until someone knocks it off (a slap, guns).
        HoldUntilKnockedOff = 1
    }
}
