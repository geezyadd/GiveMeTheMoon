namespace Features.AudioModule {
    // Local: whether the session's background music (AmbienceModule) plays now. Off until the place the player is in turns
    // it on: the lobby never does, the dive does once its opening is over.
    public sealed class SessionMusicModel {
        public bool IsOn { get; set; }
    }
}
