using Zenject;

namespace Features.PoiChallengeModule {
    public sealed class PoiChallengeModuleInstaller : Installer<PoiChallengeModuleInstaller> {
        public override void InstallBindings() =>
            Container.BindInterfacesTo<PoiChallengePrefabRegistrationSystem>().AsSingle();
    }
}
