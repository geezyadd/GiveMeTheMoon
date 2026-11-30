using Features.PirateModule.Island;

namespace Features.PirateModule.Core {
    public interface IPirateSpawnService {
        // On the server: spawns the configured number of pirates on the island, each at its own walk point, with no
        // owner.
        void ServerSpawnOn(PirateIsland island);

        // On the server: spawns one pirate at a walk point that no pirate stands at and no living player can see;
        // false when there is no such point now.
        bool ServerTrySpawnUnseen(PirateIsland island);

        // Removes the pirates whose island sleeps or is gone (a point of interest's platform taken down with the field).
        void ServerRemoveWithoutIsland();
    }
}
