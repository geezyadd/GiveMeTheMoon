using Zenject;

namespace Features.PoiDanceModule {
    public sealed class PoiDanceModuleInstaller : Installer<PoiDanceModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IPoiDanceCatalog>().To<PoiDanceCatalog>().AsSingle();
            Container.Bind<IPoiDancerProbe>().To<PoiDancerProbe>().AsTransient();
            Container.BindInterfacesTo<PoiDanceCatalogValidator>().AsSingle();
        }
    }
}
