namespace Features.VoiceModule.Speakers {
    // How this peer plays a player's voice.
    public enum VoiceSpeakerKind {
        // Not heard.
        None = 0,
        // The 3D event, from the player's mouth.
        Spatial = 1,
        // The 2D event, the same everywhere.
        Flat = 2,
    }
}
