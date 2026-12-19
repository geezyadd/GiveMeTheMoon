namespace Features.PlayerLifeModule.Scripts {
    // The running scene's respawn place, set by the scene on every peer. With one, a dead player comes back by themselves
    // and the crew is never sent to the lobby for being dead; without one death lasts as before.
    public sealed class PlayerRespawnModel {
        public IPlayerRespawnPlace Place { get; private set; }

        public bool IsOn => Place != null;

        public void Set(IPlayerRespawnPlace place) =>
            Place = place;

        // Only the set one may clear: a closing old scene must not clear a new one's.
        public void Clear(IPlayerRespawnPlace place) {
            if (Place == place)
                Place = null;
        }
    }
}
