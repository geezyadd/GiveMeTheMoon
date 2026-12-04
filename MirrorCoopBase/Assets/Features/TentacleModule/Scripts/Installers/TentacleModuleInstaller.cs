using Features.TentacleModule.Scripts.Network;
using Features.TentacleModule.Scripts.Server;
using Features.TentacleModule.Scripts.View;
using Zenject;

namespace Features.TentacleModule.Scripts.Installers {
    public sealed class TentacleModuleInstaller : Installer<TentacleModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<TentacleServer>().AsSingle();
            Container.BindInterfacesTo<TentacleHoldSystem>().AsSingle();
            Container.BindInterfacesTo<TentacleThreatHandler>().AsSingle();
            Container.BindInterfacesTo<TentacleGrabberThreatHandler>().AsSingle();
            Container.Bind<TentacleWeaponTarget>().AsSingle();
            Container.BindInterfacesTo<TentacleWeaponTargetSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<TentacleShowSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<TentacleCatchableRegistry>().AsSingle();
            Container.Bind<ITentacleNetworkChannel>().To<TentacleNetworkChannel>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<TentacleTestStandDebugSystem>().AsSingle();
#endif
        }
    }
}
