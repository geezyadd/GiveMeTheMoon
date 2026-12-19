using UnityEngine;

namespace Features.ShopModule.Scripts.Core {
    // A buyer the trader can hit in the head with what they bought.
    public interface IShopThrowCatcher {
        // False when there is no head to hit: the buyer is dead or left the game.
        public bool TryGetHead(out Vector3 head);
        // Server: the thrown item hit the head at this velocity.
        public void ServerTakeThrowHit(Vector3 velocity);
    }
}
