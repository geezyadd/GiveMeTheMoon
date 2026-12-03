using Zenject;

namespace Features.PoiFakeCardsModule {
    public sealed class PoiFakeCardsModuleInstaller : Installer<PoiFakeCardsModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IPoiFakeCardFactory>().To<PoiFakeCardFactory>().AsSingle();
            Container.Bind<IPoiFakeCardsTakenConstellations>().To<PoiFakeCardsTakenConstellations>().AsSingle();
            Container.BindInterfacesTo<PoiFakeCardsPrefabRegistrationSystem>().AsSingle();
        }
    }
}
