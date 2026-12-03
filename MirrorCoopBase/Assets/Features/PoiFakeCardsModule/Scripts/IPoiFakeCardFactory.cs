using Mirror;
using UnityEngine;

namespace Features.PoiFakeCardsModule {
    public interface IPoiFakeCardFactory {
        // The server only: a fake card at the pose, its fuse burning from now, handed to the player if their hands are
        // free (else it lies there).
        public void ServerCreate(Pose pose, NetworkIdentity holder);
    }
}
