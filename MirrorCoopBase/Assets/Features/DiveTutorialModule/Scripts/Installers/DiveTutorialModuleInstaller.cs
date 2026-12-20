using Zenject;

namespace Features.DiveTutorialModule.Installers {
    public sealed class DiveTutorialModuleInstaller : Installer<DiveTutorialModuleInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesTo<DiveTutorialHintSystem>().AsSingle();
            Container.BindInterfacesAndSelfTo<DiveTutorialMarkerSystem>().AsSingle();
        }
    }
}
