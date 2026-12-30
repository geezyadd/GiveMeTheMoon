namespace Features.GrabModule.Scripts {
    public interface IHeldItemRelease {
        public void ServerReleaseHeld();
        public void ServerDropEverything();
        // Empties the hand and keeps what is in the inventory; ServerTakeOut puts the selected item back into it.
        public void ServerPutAway();
        public void ServerTakeOut();
    }
}
