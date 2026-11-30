using Zenject;

namespace Features.VignetteModule {
    public sealed class VignetteModuleInstaller : Installer<VignetteModuleInstaller> {
        public override void InstallBindings() =>
            Container.BindInterfacesTo<VignetteService>().AsSingle();
    }
}
