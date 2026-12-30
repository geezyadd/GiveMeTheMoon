using Zenject;

namespace Features.BackpackFlightModule {
    public sealed class BackpackFlightModuleInstaller : Installer<BackpackFlightModuleInstaller> {
        public override void InstallBindings() =>
            Container.Bind<BackpackHintModel>().AsSingle();
    }
}
