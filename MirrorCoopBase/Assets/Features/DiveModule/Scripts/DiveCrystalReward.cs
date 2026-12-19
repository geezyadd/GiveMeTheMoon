using Features.DiveModule.Death;
using Mirror;
using UnityEngine;

namespace Features.DiveModule {
    // The server's side of a broken rock's crystals: they go into the pocket of the player who gets them, at once; the
    // flying crystals are the picture of it (DiveCrystalBurst). What does not fit in the pocket, or
    // everything when nobody is alive, stays at the rock for anyone to take (DiveDroppedCrystals).
    public sealed class DiveCrystalReward : MonoBehaviour {
        [SerializeField] private DiveDroppedCrystals _dropped;

        public void ServerPay(DiveAsteroidHealth rock) {
            if (rock.TryGetComponent(out DiveAsteroid asteroid) == false ||
                asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            int collected = rock.ServerCollectedCount;
            if (collected > 0 &&
                NetworkServer.spawned.TryGetValue(rock.ServerCollectorNetId, out NetworkIdentity collector) &&
                collector.TryGetComponent(out PlayerCrystals crystals))
                crystals.ServerAdd(collected, (long)collected * sizeClass.CrystalPrice);

            int left = sizeClass.CrystalCount - collected;
            if (left > 0)
                _dropped.ServerDrop(new DiveCrystalDrop {
                    Point = rock.transform.position,
                    RockSize = rock.transform.localScale.x,
                    Length = sizeClass.CrystalLength,
                    Count = left,
                    Worth = (long)left * sizeClass.CrystalPrice
                });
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
