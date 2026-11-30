using Features.TelescopeModule.Local;
using Zenject;

namespace Features.TelescopeModule {
    public sealed class TelescopeModuleInstaller : Installer<TelescopeModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<TelescopeInput>().AsSingle();
            Container.Bind<TelescopeView>().AsSingle();
            Container.BindInterfacesTo<TelescopeObservingSystem>().AsSingle();
        }
    }
}
