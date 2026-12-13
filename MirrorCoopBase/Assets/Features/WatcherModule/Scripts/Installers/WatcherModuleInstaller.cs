using Features.WatcherModule.Core;
using Features.WatcherModule.Server;
using Features.WatcherModule.Systems;
using Zenject;

namespace Features.WatcherModule.Installers {
    public sealed class WatcherModuleInstaller : Installer<WatcherModuleInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesTo<WatcherPathRule>().AsSingle();
            Container.BindInterfacesTo<WatcherHullRule>().AsSingle();
            Container.BindInterfacesTo<WatcherTargetRule>().AsSingle();
            Container.BindInterfacesTo<WatcherFlightRule>().AsSingle();
            Container.BindInterfacesTo<WatcherClipRule>().AsSingle();
            Container.BindInterfacesTo<WatcherDamageRule>().AsSingle();
            Container.BindInterfacesTo<WatcherTailSpringRule>().AsSingle();
            Container.BindInterfacesTo<WatcherShipSenses>().AsSingle();
            Container.BindInterfacesTo<WatcherBiteService>().AsSingle();
            Container.BindInterfacesTo<WatcherSpawnService>().AsSingle();
            Container.BindInterfacesTo<WatcherThreatHandler>().AsSingle();
            Container.BindInterfacesTo<WatcherCleanupSystem>().AsSingle();
            Container.BindInterfacesTo<WatcherPrefabRegistrationSystem>().AsSingle();
        }
    }
}
