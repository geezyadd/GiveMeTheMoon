using Zenject;

namespace Features.GameCoreModule.Scripts.Installers {
    // The lobby's scene context. The constellation sky is installed for the whole session in GlobalSceneInstaller
    // since 2026-11-29 (the contract points light constellations in the game too).
    public sealed class LobbySceneInstaller : MonoInstaller<LobbySceneInstaller> {
        public override void InstallBindings() { }
    }
}
