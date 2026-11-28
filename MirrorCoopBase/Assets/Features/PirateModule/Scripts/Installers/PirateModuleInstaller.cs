using Features.PirateModule.Brain;
using Features.PirateModule.Core;
using Features.PirateModule.Systems;
using Zenject;

namespace Features.PirateModule.Installers {
    public sealed class PirateModuleInstaller : Installer<PirateModuleInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesTo<PirateSpawnPointRule>().AsSingle();
            Container.BindInterfacesTo<PirateWalkRule>().AsSingle();
            Container.BindInterfacesTo<PirateSightRule>().AsSingle();
            Container.BindInterfacesTo<PirateReturnRule>().AsSingle();
            Container.BindInterfacesTo<PirateDamageRule>().AsSingle();
            Container.BindInterfacesTo<PiratePatrolRule>().AsSingle();
            Container.BindInterfacesTo<PirateShootRule>().AsSingle();
            Container.Bind<PirateIslandClaims>().AsSingle();
            Container.Bind<PirateSenses>().AsSingle();
            Container.BindInterfacesTo<PirateSpawnService>().AsSingle();
            Container.BindInterfacesTo<PiratePrefabRegistrationSystem>().AsSingle();
            Container.BindInterfacesTo<PirateDriftSystem>().AsSingle();
            Container.BindInterfacesTo<PirateRespawnSystem>().AsSingle();
        }
    }
}
