using Mirror;

namespace Features.FloatingControllerModule {
    // Which peer simulates a body itself (its float spring, its movement, its state packets): the owner of a player's
    // body, or the server for a body nobody owns (an AI body such as a lobby pirate). Every other peer runs a copy.
    public static class BodySimulationAuthority {
        public static bool SimulatesSelf(NetworkIdentity identity) =>
            identity.isOwned || IsServerBody(identity);

        // A body the server spawned without an owner: only the server simulates it.
        public static bool IsServerBody(NetworkIdentity identity) =>
            identity.isServer && identity.connectionToClient == null;
    }
}
