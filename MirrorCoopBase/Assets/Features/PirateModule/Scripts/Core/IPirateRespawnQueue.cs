using Features.PirateModule.Island;

namespace Features.PirateModule.Core {
    public interface IPirateRespawnQueue {
        // On the server: a pirate of the island is gone; a new one appears there after the configured respawn time.
        void ServerSchedule(PirateIsland island);
    }
}
