using Features.PoiPathModule.Core;
using Zenject;

namespace Features.PoiPathModule {
    public sealed class PoiPathModuleInstaller : Installer<PoiPathModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IPoiPathRule>().To<PoiPathRule>().AsSingle();
            Container.Bind<IPoiPathBodyProbe>().To<PoiPathBodyProbe>().AsTransient();
        }
    }
}
