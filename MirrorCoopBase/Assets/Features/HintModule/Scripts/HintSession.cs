using Features.GameCoreModule.Contracts;
using Features.GrabModule.Scripts;

namespace Features.HintModule {
    public sealed class HintSession : IGameplaySession {
        private readonly HoveredInteractableModel _hoveredInteractableModel;

        public HintSession(HoveredInteractableModel hoveredInteractableModel) =>
            _hoveredInteractableModel = hoveredInteractableModel;

        public void CleanupGameplay() =>
            _hoveredInteractableModel.Clear();

        public void RestartGameplay() =>
            _hoveredInteractableModel.Clear();
    }
}
