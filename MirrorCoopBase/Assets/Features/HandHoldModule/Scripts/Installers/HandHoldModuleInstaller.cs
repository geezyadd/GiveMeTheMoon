using Zenject;

namespace Features.HandHoldModule.Installers {
    public sealed class HandHoldModuleInstaller : Installer<HandHoldModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<HandHoldRegistry>().AsSingle();
            Container.BindInterfacesTo<HandHoldPairingSystem>().AsSingle();
        }
    }
}
