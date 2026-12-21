using Features.DiveTutorialModule.Crewmates;
using Features.DiveTutorialModule.Death;
using Zenject;

namespace Features.DiveTutorialModule.Installers {
    public sealed class DiveTutorialModuleInstaller : Installer<DiveTutorialModuleInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesTo<DiveTutorialHintSystem>().AsSingle();
            Container.BindInterfacesTo<DiveDeathMarkSystem>().AsSingle();
            Container.Bind<DiveFaintedCrewmateFinder>().AsSingle();
            Container.BindInterfacesAndSelfTo<DiveTutorialMarkerSystem>().AsSingle();
        }
    }
}
