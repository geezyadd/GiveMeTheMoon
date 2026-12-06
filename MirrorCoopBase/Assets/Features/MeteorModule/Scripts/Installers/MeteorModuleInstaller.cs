using Features.MeteorModule.Scripts.Core;
using Features.MeteorModule.Scripts.Network;
using Features.MeteorModule.Scripts.Server;
using Features.MeteorModule.Scripts.View;
using Features.SonarModule.Contracts;
using Zenject;

namespace Features.MeteorModule.Scripts.Installers {
    public sealed class MeteorModuleInstaller : Installer<MeteorModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IMeteorRandom>().To<MeteorRandom>().AsSingle();
            Container.Bind<MeteorShowerPlanner>().AsSingle();
            Container.Bind<MeteorShowerServer>().AsSingle();
            Container.Bind<MeteorShipVelocity>().AsSingle();
            Container.Bind<MeteorShipImpact>().AsSingle();
            Container.BindInterfacesTo<MeteorShowerSystem>().AsSingle();
            Container.BindInterfacesTo<MeteorShowerThreatHandler>().AsSingle();
            Container.Bind<MeteorWeaponTarget>().AsSingle();
            Container.BindInterfacesTo<MeteorWeaponTargetSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<MeteorShowerView>().AsSingle();
            Container.Bind<ISonarLiveContactSource>().To<Sonar.MeteorSonarContactSource>().AsSingle();
            Container.Bind<IMeteorNetworkChannel>().To<MeteorNetworkChannel>().AsSingle();
        }
    }
}
