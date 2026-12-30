using Features.DiveTutorialModule;
using Features.DiveTutorialModule.Gathering;
using Features.DiveTutorialModule.Gathering.Generated;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;
using Zenject;

namespace Features.StarTelevisionModule.Search {
    // Server: the search on the cartridge's island begins only once everyone alive has stood on it together, anew for every
    // cartridge, by the rule of the first platform (DiveGatheringRule). Syncs how many are there.
    public sealed class StarIslandGathering : IslandGatheringBridge {
        [SerializeField] private OverboardArea _island;
        [SerializeField] private StarSearch _search;

        private DiveTutorialConfiguration _configuration;
        private DiveCrewPresence _presence;
        private float _togetherSeconds;

        [Inject]
        private void InjectDependencies(DiveTutorialConfiguration configuration, IPlayerBodyRegistry bodyRegistry,
                                        IShipOverboardRule overboardRule) {
            _configuration = configuration;
            _presence = new DiveCrewPresence(bodyRegistry, _island, overboardRule);
        }

        private void OnDestroy() =>
            _presence?.Dispose();

        private void Update() {
            if (isServer == false || _presence == null)
                return;

            if (_search.IsCartridgeLocked == false) {
                _togetherSeconds = 0f;
                Sync(default);
            } else if (State.Phase != DiveGatheringPhase.Gathered) {
                Gather();
            }
        }

        private void Gather() {
            _presence.Count();
            bool isTogether = DiveGatheringRule.IsTogether(_presence.OnPlatform, _presence.Crew);
            _togetherSeconds = isTogether ? _togetherSeconds + Time.deltaTime : 0f;
            Sync(new IslandGatheringState {
                Phase = DiveGatheringRule.Next(State.Phase, _presence.NearestDistance <= _configuration.IslandGatheringStartDistance,
                    _togetherSeconds, _configuration.GatheringTogetherSeconds),
                OnPlatform = _presence.OnPlatform,
                Crew = _presence.Crew
            });
        }

        private void Sync(IslandGatheringState state) {
            if (state.Equals(State) == false)
                ServerSetState(state);
        }
    }
}
