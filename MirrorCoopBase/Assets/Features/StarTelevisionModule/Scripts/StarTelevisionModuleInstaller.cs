using Features.StarTelevisionModule.Search;
using Zenject;

namespace Features.StarTelevisionModule {
    public sealed class StarTelevisionModuleInstaller : Installer<StarTelevisionModuleInstaller> {
        public override void InstallBindings() =>
            Container.Bind<StarRevealTiming>().AsSingle();
    }
}
