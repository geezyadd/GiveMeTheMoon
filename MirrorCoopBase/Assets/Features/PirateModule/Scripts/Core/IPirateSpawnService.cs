using Features.PirateModule.Island;

namespace Features.PirateModule.Core {
    public interface IPirateSpawnService {
        // On the server: spawns the configured number of pirates on the island, each at its own walk point, with no
        // owner.
        void ServerSpawnOn(PirateIsland island);
    }
}
