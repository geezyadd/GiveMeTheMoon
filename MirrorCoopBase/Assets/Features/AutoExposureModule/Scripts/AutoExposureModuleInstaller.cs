using Zenject;

namespace Features.AutoExposureModule {
    public sealed class AutoExposureModuleInstaller : Installer<AutoExposureModuleInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesTo<AutoExposureRenderPass>().AsSingle();
            Container.BindInterfacesTo<AutoExposureSystem>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<AutoExposureDebugSystem>().AsSingle();
#endif
        }
    }
}
