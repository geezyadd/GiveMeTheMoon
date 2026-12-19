using Mirror;
using UnityEngine;

namespace Features.DiveModule {
    // The server's side of a broken rock's crystals: they go into the pocket of the player who gets them, at once; the
    // flying crystals are the picture of it (DiveCrystalBurst). What does not fit in the pocket is lost.
    public sealed class DiveCrystalReward : MonoBehaviour {
        public void ServerPay(DiveAsteroidHealth rock) {
            if (rock.TryGetComponent(out DiveAsteroid asteroid) == false ||
                asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            if (rock.ServerCollectedCount <= 0 ||
                NetworkServer.spawned.TryGetValue(rock.ServerCollectorNetId, out NetworkIdentity collector) == false)
                return;

            if (collector.TryGetComponent(out PlayerCrystals crystals))
                crystals.ServerAdd(rock.ServerCollectedCount, (long)rock.ServerCollectedCount * sizeClass.CrystalPrice);
        }

        // A run starts with empty pockets: the models outlive the last run.
        public void ServerEmptyPockets() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (connection.identity != null && connection.identity.TryGetComponent(out PlayerCrystals crystals))
                    crystals.ServerTake(crystals.Worth);
            }
        }
    }
}
