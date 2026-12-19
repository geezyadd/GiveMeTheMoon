using Features.DiveModule.Opening;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Death {
    // Dead divers come back in front of the trader's window.
    public sealed class DiveRespawnPlace : MonoBehaviour, IPlayerRespawnPlace {
        [SerializeField] private DiveOpeningPlaces _places;

        private PlayerRespawnModel _respawnModel;

        [Inject]
        private void InjectDependencies(PlayerRespawnModel respawnModel) =>
            _respawnModel = respawnModel;

        private void Start() =>
            _respawnModel.Set(this);

        private void OnDestroy() =>
            _respawnModel?.Clear(this);

        public Pose TakePose() =>
            _places.TakePose();
    }
}
