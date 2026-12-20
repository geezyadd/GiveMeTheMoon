using Features.CustomizationModule.Scripts.Configurations;
using Features.MvpModule;
using Features.AddressablesConstantsGenerator.Generated;
using Features.PlayerReplicaModule.Configuration;
using Features.CameraModule.Scripts;
using Features.CameraModule.Scripts.ViewMotion;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Configurations;
using Features.DirectorModule.Scripts.Configuration;
using Features.MeteorModule.Scripts.Configuration;
using Features.TentacleModule.Scripts.Configuration;
using Features.WatcherModule.Configuration;
using Features.FlybyModule.Scripts.Configuration;
using Features.TraderModule.Scripts.Configuration;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Features.TelescopeModule;
using Features.VignetteModule;
using Features.ExplosionModule.Configuration;
using Features.AmbienceModule;
using Features.CharacterMovableModule.Scripts.PlayerStats;
using Features.FlightFieldModule.Scripts.Configuration;
using Features.FlightFieldModule.Scripts.Structures;
using Features.GrabModule.Scripts;
using Features.HandHoldModule;
using Features.HintModule;
using Features.GrappleModule;
using Features.DiveModule;
using Features.DiveTutorialModule;
using Features.InventoryModule.Scripts;
using Features.OxygenModule.Scripts;
using Features.BackpackModule;
using Features.LobbyModule.Scripts;
using Features.PirateModule.Configuration;
using Features.PoiChallengeModule;
using Features.PoiDanceModule;
using Features.PoiEyeModule;
using Features.PoiFakeCardsModule;
using Features.PoiPathModule;
using Features.PlayerLifeModule.Scripts;
using Features.PlayerProfileModule.Scripts;
using Features.SavingSystemModule;
using Features.ShipDamageModule.Scripts.Damage;
using Features.ShipImpactModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Hull;
using Features.ShipModule.Scripts.Overboard;
using Features.PlayerAnimationModule;
using Features.EmoteModule;
using Features.EmoteModule.Data;
using Features.ShipModule.Scripts.Throttle;
using Features.ShopModule.Scripts.Configurations;
using Features.SonarModule.Scripts.Configurations;
using Features.SettingsModule.Data;
using Features.SettingsModule.UI;
using Features.SettingsModule.Video;
using Features.SpaceHazeModule.Scripts.Configurations;
using Features.VoiceModule;
using Features.WeaponModule.Scripts.Definitions;
using Features.Zenject.Zenject.Addons.AddressablesConfigurationsLoader;
using Game.Connection;
using Zenject;

namespace Features.GameCoreModule.Scripts.Installers {
    public sealed class ConfigurationInstaller : Installer<ConfigurationInstaller> {
        public override void InstallBindings() {
            Container.BindConfigurationFromAddressables<ConnectionConfig>(Address.Configurations.ConnectionConfig_Default)
                .AsSingle();
            Container.BindConfigurationFromAddressables<ShipRunConfig>(Address.Configurations.ShipRunConfig_Default)
                .AsSingle();
            Container.BindConfigurationFromAddressables<ShipFlightSettings>(Address.Configurations.ShipFlightConfig_Default)
                .AsSingle();
            Container.BindConfigurationFromAddressables<ShipAccumulativeStatsConfiguration>(
                    Address.Configurations.ShipAccumulativeStatsConfiguration_Default)
                .AsSingle();
            Container.BindConfigurationFromAddressables<ShipHullConfiguration>(Address.Configurations.ShipHullConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShipDamageConfiguration>(Address.Configurations.ShipDamageConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShipHullHudConfiguration>(Address.Configurations.ShipHullHudConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShipRockImpactConfiguration>(Address.Configurations.ShipRockImpactConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<HintCatalog>(Address.Configurations.HintCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShipThrottleConfiguration>(Address.Configurations.ShipThrottleConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShipOverboardConfiguration>(Address.Configurations.ShipOverboardConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PlayerAnimationConfiguration>(Address.Configurations.PlayerAnimationConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<EmoteCatalog>(Address.Configurations.EmoteCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<EmoteWheelConfiguration>(Address.Configurations.EmoteWheelConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShopCatalog>(Address.Configurations.ShopCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<WalletConfiguration>(Address.Configurations.WalletConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShopKioskConfiguration>(Address.Configurations.ShopKioskConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ReviveConfiguration>(Address.Configurations.ReviveConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PlayerStatsConfiguration>(Address.Configurations.PlayerStatsConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PlayerDamageConfiguration>(Address.Configurations.PlayerDamageConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PlayerLifeConfiguration>(Address.Configurations.PlayerLifeConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<GrabConfiguration>(Address.Configurations.GrabConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<InventoryConfiguration>(Address.Configurations.InventoryConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<OxygenConfiguration>(Address.Configurations.OxygenConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<Features.UpgradeModule.UpgradeCatalog>(Address.Configurations.UpgradeCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<BackpackCatalog>(Address.Configurations.BackpackCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PlayerNameplateConfiguration>(Address.Configurations.PlayerNameplateConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<CustomizationPaletteConfiguration>(Address.Configurations.CustomizationPaletteConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ModuleCatalog>(Address.Configurations.ModuleCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ShipStationCatalog>(Address.Configurations.ShipStationCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<SonarConfiguration>(Address.Configurations.SonarConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<SpaceHazeConfiguration>(Address.Configurations.SpaceHazeConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ReplicaConfiguration>(Address.Configurations.ReplicaConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<HandHoldConfiguration>(Address.Configurations.HandHoldConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<Features.BackpackFlightModule.BackpackFlightConfiguration>(Address.Configurations.BackpackFlightConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<GrappleConfiguration>(Address.Configurations.GrappleConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<DiveTutorialConfiguration>(Address.Configurations.DiveTutorialConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<DiveAsteroidFieldConfiguration>(Address.Configurations.DiveAsteroidFieldConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<Features.DiveModule.Veins.DiveRockVeinConfiguration>(Address.Configurations.DiveRockVeinConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<Features.DiveModule.Opening.DiveStartConfiguration>(Address.Configurations.DiveStartConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<Features.DiveModule.Sale.CrystalSaleConfiguration>(Address.Configurations.CrystalSaleConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<CameraCatalog>(Address.Configurations.CameraCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FirstPersonViewMotionConfiguration>(Address.Configurations.FirstPersonViewMotionConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<Features.CameraModule.Scripts.SpeedLines.SpeedLinesConfiguration>(Address.Configurations.SpeedLinesConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<WindowsRootConfiguration>(
                Address.Configurations.WindowsRootConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FlightFieldConfiguration>(Address.Configurations.FlightFieldConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FieldStructureCatalog>(Address.Configurations.FieldStructureCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FlightFieldDecorConfiguration>(Address.Configurations.FlightFieldDecorConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FieldRockDurabilityConfiguration>(Address.Configurations.FieldRockDurabilityConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FieldTargetCatalog>(Address.Configurations.FieldTargetCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FieldTargetConfiguration>(Address.Configurations.FieldTargetConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<WeaponCatalog>(Address.Configurations.WeaponCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<WeaponHitRuleConfiguration>(Address.Configurations.WeaponHitRuleConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ExplosionConfiguration>(Address.Configurations.ExplosionConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<AmbienceConfiguration>(Address.Configurations.AmbienceConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<VoiceConfiguration>(Address.Configurations.VoiceConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<SettingsCatalog>(Address.Configurations.SettingsCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<VideoSettingsConfiguration>(Address.Configurations.VideoSettingsConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<SettingsWindowConfiguration>(Address.Configurations.SettingsWindowConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<SavingSystemConfiguration>(Address.Configurations.SavingSystemConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ConstellationCatalog>(Address.Configurations.ConstellationCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ConstellationHighlightConfiguration>(Address.Configurations.ConstellationHighlightConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<CelestialSkyFrameConfiguration>(Address.Configurations.CelestialSkyFrameConfiguration_LobbySky).AsSingle();
            Container.BindConfigurationFromAddressables<ConstellationSearchConfiguration>(Address.Configurations.ConstellationSearchConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<TelescopeConfiguration>(Address.Configurations.TelescopeConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<VignetteConfiguration>(Address.Configurations.VignetteConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PirateConfiguration>(Address.Configurations.PirateConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ContractTierCatalog>(Address.Configurations.ContractTierCatalog_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ContractBoardConfiguration>(Address.Configurations.ContractBoardConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<ContractSkyConfiguration>(Address.Configurations.ContractSkyConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PoiChallengeConfiguration>(Address.Configurations.PoiChallengeConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PoiPathConfiguration>(Address.Configurations.PoiPathConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PoiDanceConfiguration>(Address.Configurations.PoiDanceConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PoiEyeConfiguration>(Address.Configurations.PoiEyeConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<PoiFakeCardsConfiguration>(Address.Configurations.PoiFakeCardsConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<DirectorConfiguration>(Address.Configurations.DirectorConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<MeteorShowerConfiguration>(Address.Configurations.MeteorShowerConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<TentacleConfiguration>(Address.Configurations.TentacleConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<WatcherConfiguration>(Address.Configurations.WatcherConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<TraderConfiguration>(Address.Configurations.TraderConfiguration_Default).AsSingle();
            Container.BindConfigurationFromAddressables<FlybyConfiguration>(Address.Configurations.FlybyConfiguration_Default).AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                        Container.BindConfigurationFromAddressables<Features.ShipModule.Scripts.Debug.WeaponDebugTargetConfiguration>(Address.Configurations.WeaponDebugTargetConfiguration_Default).AsSingle();
#endif
        }
    }
}
