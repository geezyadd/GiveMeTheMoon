using Mirror;

namespace Features.GrabModule.Scripts.Held {
    // Server side of an interactable that works for as long as the player holds the interact button on it. UseController
    // calls it only after its reach and CanUse checks, and lets go when either fails.
    public interface IHeldUse {
        public bool ServerTryTakeHold(NetworkIdentity user);

        public void ServerLetGo(NetworkIdentity user);
    }
}
