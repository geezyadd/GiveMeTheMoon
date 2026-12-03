using Zenject;

namespace Features.PoiEyeModule {
    public sealed class PoiEyeModuleInstaller : Installer<PoiEyeModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IPoiEyeWalkerReader>().To<PoiEyeWalkerReader>().AsSingle();
            Container.Bind<IPoiEyePlayerFinder>().To<PoiEyePlayerFinder>().AsSingle();
        }
    }
}
