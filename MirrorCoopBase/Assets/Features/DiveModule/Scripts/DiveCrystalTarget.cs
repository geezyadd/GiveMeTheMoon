using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Body;
using Mirror;
using UnityEngine;

namespace Features.DiveModule {
    // Where in a player the crystals go. The body moves in physics steps; its speed carries the point on to this frame,
    // so what follows it does not shake.
    public static class DiveCrystalTarget {
        // A player on this peer by net id.
        public static bool TryFind(uint netId, out CharacterMovableBase player) {
            player = null;
            return NetworkClient.spawned.TryGetValue(netId, out NetworkIdentity identity) && identity != null &&
                identity.TryGetComponent(out player);
        }

        public static Vector3 Point(CharacterMovableBase player) {
            IMovableBody body = player.DrivenBody;
            return body.Position + body.Velocity * (Time.time - Time.fixedTime);
        }
    }
}
