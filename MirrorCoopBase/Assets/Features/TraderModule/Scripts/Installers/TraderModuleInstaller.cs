using Features.TraderModule.Scripts.Core;
using Features.TraderModule.Scripts.Server;
using Features.TraderModule.Scripts.Systems;
using Zenject;

namespace Features.TraderModule.Scripts.Installers {
    public sealed class TraderModuleInstaller : Installer<TraderModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<TraderPlacementRule>().AsSingle();
            Container.Bind<TraderLeftBehindRule>().AsSingle();
            Container.Bind<TraderPlacement>().AsSingle();
            Container.Bind<TraderPlatformServer>().AsSingle();
            Container.BindInterfacesTo<TraderThreatHandler>().AsSingle();
            Container.BindInterfacesTo<TraderPlatformSystem>().AsSingle();
            Container.BindInterfacesTo<TraderPlatformWorldShift>().AsSingle();
            Container.BindInterfacesTo<TraderPrefabRegistrationSystem>().AsSingle();
        }
    }
}
