using Zenject;

namespace Features.AmbienceModule {
    public sealed class AmbienceModuleInstaller : Installer<AmbienceModuleInstaller> {
        public override void InstallBindings() =>
            Container.BindInterfacesTo<AmbienceSystem>().AsSingle();
    }
}
