using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Features.DiveModule.Rest {
    // Server: where the players are.
    public static class DivePlayerPlaces {
        public static void Collect(List<Vector3> places) {
            places.Clear();
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && connection.identity.TryGetComponent(out PlayerCrystals player))
                    places.Add(player.Position);
        }
    }
}
