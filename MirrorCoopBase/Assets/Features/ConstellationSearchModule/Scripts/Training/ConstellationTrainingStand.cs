using Features.ConstellationSearchModule.Data.Generated;
using Features.GrabModule.Scripts;
using Mirror;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Training {
    // The cube of the lobby's training stand: aim at it and press the interact key to start the course for the whole
    // crew, and again to stop it at any moment; the course also ends with the stand's map.
    public sealed class ConstellationTrainingStand : InteractableBase {
        private IReadOnlyConstellationSearchModel _constellationSearchModel;
        private IConstellationTrainingService _constellationTrainingService;

        [Inject]
        private void InjectDependencies(IReadOnlyConstellationSearchModel constellationSearchModel, IConstellationTrainingService constellationTrainingService) {
            _constellationSearchModel = constellationSearchModel;
            _constellationTrainingService = constellationTrainingService;
        }

        public override void OnStopServer() =>
            _constellationTrainingService.ServerStop();

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _constellationSearchModel.IsAvailable;

        public override void ServerUse(NetworkIdentity user, GrabController grab) =>
            _constellationTrainingService.ServerToggle();
    }
}
