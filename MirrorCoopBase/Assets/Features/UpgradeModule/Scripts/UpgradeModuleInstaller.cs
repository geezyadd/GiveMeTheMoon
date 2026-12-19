using Zenject;

namespace Features.UpgradeModule {
    public sealed class UpgradeModuleInstaller : Installer<UpgradeModuleInstaller> {
        public override void InstallBindings() =>
            Container.Bind<IUpgradeLevelsService>().To<UpgradeLevelsService>().AsSingle();
    }
}
