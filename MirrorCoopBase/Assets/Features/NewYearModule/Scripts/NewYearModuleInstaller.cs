using Zenject;

namespace Features.NewYearModule {
    public sealed class NewYearModuleInstaller : Installer<NewYearModuleInstaller> {
        public override void InstallBindings() {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<NewYearDebugSystem>().AsSingle();
#endif
        }
    }
}
