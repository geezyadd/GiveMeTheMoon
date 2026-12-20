using Zenject;

namespace Features.OxygenModule.Scripts {
    public sealed class OxygenModuleInstaller : Installer<OxygenModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<AirZones>().AsSingle();
            Container.BindInterfacesTo<OxygenSystem>().AsSingle();
            Container.BindInterfacesTo<WeaponAirSystem>().AsSingle();
            Container.BindInterfacesTo<AirLossSystem>().AsSingle();
        }
    }
}
