using Zenject;

namespace Features.OxygenModule.Scripts {
    public sealed class OxygenModuleInstaller : Installer<OxygenModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<AirZones>().AsSingle();
            Container.Bind<FaintService>().AsSingle();
            Container.BindInterfacesTo<OxygenSystem>().AsSingle();
            Container.BindInterfacesTo<WeaponCrushAirSystem>().AsSingle();
            Container.BindInterfacesTo<AirLossSystem>().AsSingle();
        }
    }
}
