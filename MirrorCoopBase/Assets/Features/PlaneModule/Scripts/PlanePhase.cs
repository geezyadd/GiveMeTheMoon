namespace Features.PlaneModule {
    // Where a player's ride is on this peer.
    public enum PlanePhase {
        None,
        // The plane comes and the rope pulls the player in.
        Boarding,
        Flying,
        // Out of the cabin, the jump's animation still playing.
        JumpingOut
    }
}
