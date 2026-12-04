using Features.DirectorModule.Scripts.Core;
using Features.DirectorModule.Scripts.Sensors;
using Features.DirectorModule.Scripts.Systems;
using Zenject;

namespace Features.DirectorModule.Scripts.Installers {
    public sealed class DirectorModuleInstaller : Installer<DirectorModuleInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<DirectorSensorRegistry>().AsSingle();
            Container.BindInterfacesAndSelfTo<ThreatRegistry>().AsSingle();
            Container.Bind<DirectorSampler>().AsSingle();
            Container.Bind<TensionPacing>().AsSingle();
            Container.Bind<TensionDecay>().AsSingle();
            Container.Bind<ThreatBudgetRule>().AsSingle();
            Container.Bind<ThreatSelector>().AsSingle();
            Container.Bind<PositiveCardPacing>().AsSingle();
            Container.BindInterfacesAndSelfTo<DirectorSystem>().AsSingle();
            Container.BindInterfacesTo<HullDamageTensionSystem>().AsSingle();
            Container.BindInterfacesTo<ShipDirectorSensor>().AsSingle();
            Container.BindInterfacesTo<CrewDirectorSensor>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<Diagnostics.DirectorDebugSystem>().AsSingle();
#endif
        }
    }
}
