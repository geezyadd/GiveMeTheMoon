using Zenject;

namespace Features.DangerModule {
    public sealed class DangerModuleInstaller : Installer<DangerModuleInstaller> {
        public override void InstallBindings() {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<DangerDebugSystem>().AsSingle();
#endif
        }
    }
}
