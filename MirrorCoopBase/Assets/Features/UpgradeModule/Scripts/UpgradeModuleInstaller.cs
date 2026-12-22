using Zenject;

namespace Features.UpgradeModule {
    public sealed class UpgradeModuleInstaller : Installer<UpgradeModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IUpgradeLevelsService>().To<UpgradeLevelsService>().AsSingle();
            Container.Bind<CrewUpgradesAccess>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<UpgradeDebugSystem>().AsSingle();
#endif
        }
    }
}
