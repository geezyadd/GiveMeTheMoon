using Features.GameCoreModule.Contracts;
using Zenject;

namespace Features.HintModule.Installers {
    public sealed class HintModuleInstaller : Installer<HintModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IGameplaySession>().To<HintSession>().AsSingle();
            Container.Bind<IHintKeyLabelService>().To<HintKeyLabelService>().AsSingle();
            Container.Bind<IHintLineService>().To<HintLineService>().AsSingle();
        }
    }
}
