using Zenject;

namespace Features.CompassModule {
    public sealed class CompassModuleInstaller : Installer<CompassModuleInstaller> {
        public override void InstallBindings() =>
            Container.Bind<CompassTargetFinder>().AsSingle();
    }
}
