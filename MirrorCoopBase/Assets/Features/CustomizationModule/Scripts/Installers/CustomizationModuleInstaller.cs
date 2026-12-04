using Features.CustomizationModule.Scripts.Core;
using Features.CustomizationModule.Scripts.Saving;
using Features.CustomizationModule.Scripts.Steam;
using Features.CustomizationModule.Scripts.Systems;
using Zenject;

namespace Features.CustomizationModule.Scripts.Installers {
    // The customization services and systems; the models are bound in GameCore's DataInstaller, the palette in its
    // ConfigurationInstaller, the window in its WindowsModuleInstaller.
    public sealed class CustomizationModuleInstaller : Installer<CustomizationModuleInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesTo<CustomizationPaletteConfigurationValidator>().AsSingle();
            Container.Bind<IAppearanceColorRule>().To<AppearanceColorRule>().AsSingle();
            Container.Bind<IPlayerAppearanceService>().To<PlayerAppearanceService>().AsSingle();
            Container.Bind<IPaletteSwatchService>().To<PaletteSwatchService>().AsSingle();
            Container.Bind<IAppearanceSaveService>().To<AppearanceSaveService>().AsSingle();
            Container.BindInterfacesTo<AppearanceSaveSystem>().AsSingle();
            Container.BindInterfacesTo<CustomizationWindowSystem>().AsSingle();
            Container.BindInterfacesTo<SteamAvatarService>().AsSingle();
        }
    }
}
