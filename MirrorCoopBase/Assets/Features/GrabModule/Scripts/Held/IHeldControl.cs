using Mirror;

namespace Features.GrabModule.Scripts.Held {
    // A held use the player also moves while holding it (a lever); the control decides who holds it.
    public interface IHeldControl : IHeldUse {
        // The holder's new position of the control, sent by its peer.
        public void ServerReceivePosition(NetworkIdentity user, float position);
    }
}
