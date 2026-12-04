using Features.CustomizationModule.Scripts.Installers;
using Features.PlayerReplicaModule.Installers;
using Features.CameraModule.Scripts;
using Features.CharacterMovableModule.Scripts;
using Features.ConstellationModule.Scripts.Installers;
using Features.ConstellationSearchModule.Scripts.Installers;
using Features.ContractModule.Scripts.Installers;
using Features.CoroutineRunnerModule;
using Features.LoadingScreenModule;
using Features.CrewInviteModule.Scripts.Installers;
using Features.EmoteModule;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using Features.DebugModule.Scripts.Installers;
#endif
using Features.FlightFieldModule.Scripts;
using Features.GameFlowStateMachineModule.Scripts.Installers;
using Features.GrabModule.Scripts;
using Features.InputModule.Realization.Scripts;
using Features.InventoryModule.Scripts;
using Features.PlayerLifeModule.Scripts.Installers;
using Features.PirateModule.Installers;
using Features.PoiChallengeModule;
using Features.PoiDanceModule;
using Features.PoiEyeModule;
using Features.PoiFakeCardsModule;
using Features.PoiPathModule;
using Features.PlayerProfileModule.Scripts;
using Features.ShipDamageModule.Scripts;
using Features.ShipImpactModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShopModule.Scripts.Installers;
using Features.SonarModule.Scripts.Installers;
using Features.SpaceHazeModule.Scripts.Installers;
using Features.TargetModule.Installers;
using Features.ExplosionModule.Installers;
using Features.ScreenShakeModule;
using Features.AmbienceModule;
using Features.AudioModule;
using Features.DangerModule;
using Features.DirectorModule.Scripts.Installers;
using Features.MeteorModule.Scripts.Installers;
using Features.TentacleModule.Scripts.Installers;
using Features.TraderModule.Scripts.Installers;
using Features.TelescopeModule;
using Features.VignetteModule;
using Features.SettingsModule;
using Features.VfxModule;
using Features.VoiceModule;
using Features.StagePresetModule.Scripts.Installers;
using Features.TooltipModule.Scripts.Installers;
using Features.WeaponModule.Scripts;
using Game.Connection;
using Zenject;

namespace Features.GameCoreModule.Scripts.Installers {
    public sealed class GlobalSceneInstaller : MonoInstaller<GlobalSceneInstaller> {
        public override void InstallBindings() {
            CoroutineRunnerModuleInstaller.Install(Container);
            LoadingScreenModuleInstaller.Install(Container);
            GameFlowStateMachineModuleInstaller.Install(Container);
            InputModuleInstaller.Install(Container);
            CharacterMovableModuleInstaller.Install(Container);
            PlayerReplicaModuleInstaller.Install(Container);
            TargetModuleInstaller.Install(Container);
            VfxModuleInstaller.Install(Container);
            ScreenShakeModuleInstaller.Install(Container);
            AudioModuleInstaller.Install(Container);
            SettingsModuleInstaller.Install(Container);
            ExplosionModuleInstaller.Install(Container);
            CameraModuleInstaller.Install(Container);
            GrabModuleInstaller.Install(Container);
            InventoryModuleInstaller.Install(Container);
            ShipModuleInstaller.Install(Container);
            ShipImpactModuleInstaller.Install(Container);
            ShipDamageModuleInstaller.Install(Container);
            FlightFieldModuleInstaller.Install(Container);
            WeaponModuleInstaller.Install(Container);
            PlayerLifeModuleInstaller.Install(Container);
            PlayerProfileModuleInstaller.Install(Container);
            VoiceModuleInstaller.Install(Container);
            ShopModuleInstaller.Install(Container);
            SonarModuleInstaller.Install(Container);
            ConstellationModuleInstaller.Install(Container);
            ConstellationSearchModuleInstaller.Install(Container);
            VignetteModuleInstaller.Install(Container);
            TelescopeModuleInstaller.Install(Container);
            DangerModuleInstaller.Install(Container);
            AmbienceModuleInstaller.Install(Container);
            ContractModuleInstaller.Install(Container);
            DirectorModuleInstaller.Install(Container);
            MeteorModuleInstaller.Install(Container);
            TentacleModuleInstaller.Install(Container);
            TraderModuleInstaller.Install(Container);
            EmoteModuleInstaller.Install(Container);
            SpaceHazeModuleInstaller.Install(Container);
            StagePresetModuleInstaller.Install(Container);
            TooltipModuleInstaller.Install(Container);
            CrewInviteModuleInstaller.Install(Container);
            CustomizationModuleInstaller.Install(Container);
            PirateModuleInstaller.Install(Container);
            PoiChallengeModuleInstaller.Install(Container);
            PoiDanceModuleInstaller.Install(Container);
            PoiPathModuleInstaller.Install(Container);
            PoiEyeModuleInstaller.Install(Container);
            PoiFakeCardsModuleInstaller.Install(Container);
            ConnectionModuleInstaller.Install(Container);
            WindowsModuleInstaller.Install(Container);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            DebugModuleInstaller.Install(Container);
#endif
            Container.BindInterfacesTo<GameplaySessionLifecycle>().AsSingle();
            Container.BindInterfacesTo<SessionDroppedMenuSystem>().AsSingle();
            Container.BindInterfacesTo<FieldNetworkedPrefabSystem>().AsSingle();
            Container.BindInterfacesTo<ExplosionNetworkChannelSystem>().AsSingle();
            Container.BindInterfacesTo<MeteorNetworkChannelSystem>().AsSingle();
            Container.BindInterfacesTo<TentacleNetworkChannelSystem>().AsSingle();
        }
    }
}
