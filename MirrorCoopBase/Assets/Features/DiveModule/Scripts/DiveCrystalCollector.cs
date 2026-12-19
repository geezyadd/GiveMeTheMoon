using Mirror;
using UnityEngine;

namespace Features.DiveModule {
    // Who gets the crystals of a broken rock: the living player nearest to it. The server picks, every peer shows the same.
    public static class DiveCrystalCollector {
        // The player's net id, 0 when nobody is alive.
        public static uint ServerFindNearest(Vector3 point) {
            uint nearest = 0;
            float least = float.PositiveInfinity;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (connection.identity == null || connection.identity.TryGetComponent(out PlayerCrystals player) == false ||
                    player.IsAlive == false)
                    continue;

                float distance = (player.Position - point).sqrMagnitude;
                if (distance >= least)
                    continue;

                least = distance;
                nearest = connection.identity.netId;
            }

            return nearest;
        }

        // How many of a rock's crystals the player has room for.
        public static int ServerCountFitting(uint playerNetId, int crystals) =>
            NetworkServer.spawned.TryGetValue(playerNetId, out NetworkIdentity player) &&
            player.TryGetComponent(out PlayerCrystals pocket)
                ? pocket.CountFitting(crystals)
                : 0;
    }
}
