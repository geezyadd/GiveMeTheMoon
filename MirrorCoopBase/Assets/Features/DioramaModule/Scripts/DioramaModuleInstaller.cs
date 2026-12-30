using Zenject;

namespace Features.DioramaModule {
    public sealed class DioramaModuleInstaller : Installer<DioramaModuleInstaller> {
        public override void InstallBindings() {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<Stand.DioramaStandsDebugSystem>().AsSingle();
#endif
        }
    }
}
