using Features.FlybyModule.Scripts.Core;
using Features.FlybyModule.Scripts.Server;
using Features.FlybyModule.Scripts.Systems;
using Zenject;

namespace Features.FlybyModule.Scripts.Installers {
    public sealed class FlybyModuleInstaller : Installer<FlybyModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<FlybyPathRule>().AsSingle();
            Container.Bind<FlybyPathPlanner>().AsSingle();
            Container.Bind<FlybyServer>().AsSingle();
            Container.BindInterfacesTo<FlybyThreatHandler>().AsSingle();
            Container.BindInterfacesTo<FlybySystem>().AsSingle();
            Container.BindInterfacesTo<FlybyPrefabRegistrationSystem>().AsSingle();
        }
    }
}
