using Features.DiveModule.Death;
using Features.DiveModule.Progress;
using Features.NetworkModelModule.Scripts;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // The server's side of a broken rock's crystals: they go into the pocket of the player who gets them, at once; the
    // flying crystals are the picture of it (DiveCrystalBurst). What does not fit in the pocket, or
    // everything when nobody is alive, stays at the rock for anyone to take (DiveDroppedCrystals).
    public sealed class DiveCrystalReward : MonoBehaviour {
        [SerializeField] private DiveDroppedCrystals _dropped;
        [SerializeField] private DiveProgress _progress;

        private IRunLog _runLog;
        private DiveFieldPlaceModel _place;
        private IPlayerIdentityService _identities;

        [Inject]
        private void InjectDependencies(IRunLog runLog, DiveFieldPlaceModel place, IPlayerIdentityService identities) {
            _identities = identities;
            _runLog = runLog;
            _place = place;
        }

        public void ServerPay(DiveAsteroidHealth rock) {
            if (rock.TryGetComponent(out DiveAsteroid asteroid) == false ||
                asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            DiveRockBreakLog.Write(_runLog, rock, sizeClass, _place.Centre);
            ServerTeach(rock, sizeClass.Experience);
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

        // Everyone who hit the rock learns from it, each the whole of it. One that only a drone, a plane or a bomb hit teaches
        // the player who gets its crystals.
        private void ServerTeach(DiveAsteroidHealth rock, int experience) {
            Vector3 from = rock.transform.position;
            foreach (PlayerKey player in rock.ServerHitters)
                _progress.ServerAddExperience(player, experience, from);

            if (rock.ServerHitters.Count == 0 &&
                NetworkServer.spawned.TryGetValue(rock.ServerCollectorNetId, out NetworkIdentity collector) &&
                collector.connectionToClient != null)
                _progress.ServerAddExperience(_identities.GetKey(collector.connectionToClient), experience, from);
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
