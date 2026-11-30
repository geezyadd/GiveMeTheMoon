using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Systems;
using Zenject;

namespace Features.ConstellationModule.Scripts.Installers {
    public sealed class ConstellationModuleInstaller : Installer<ConstellationModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IConstellationMeshBuilder>().To<ConstellationMeshBuilder>().AsSingle();
            Container.Bind<IConstellationRevealTimelineFactory>().To<ConstellationRevealTimelineFactory>().AsSingle();
            Container.Bind<IConstellationFadeRule>().To<ConstellationFadeRule>().AsSingle();
            Container.Bind<IConstellationSkyStateRule>().To<ConstellationSkyStateRule>().AsSingle();
            Container.Bind<IConstellationService>().To<ConstellationService>().AsSingle();
            Container.Bind<IConstellationChartBuilder>().To<ConstellationChartBuilder>().AsSingle();
            Container.BindInterfacesTo<ConstellationRevealSystem>().AsSingle();
            Container.BindInterfacesTo<ConstellationStarSoundSystem>().AsSingle();
            Container.BindInterfacesTo<ConstellationSkyYawSystem>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<ConstellationDebugSystem>().AsSingle();
#endif
        }
    }
}
