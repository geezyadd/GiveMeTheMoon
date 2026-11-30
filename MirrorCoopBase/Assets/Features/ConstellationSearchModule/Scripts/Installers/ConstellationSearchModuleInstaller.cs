using Features.ConstellationSearchModule.Scripts.Core;
using Features.ConstellationSearchModule.Scripts.Course;
using Features.ConstellationSearchModule.Scripts.Systems;
using Features.ConstellationSearchModule.Scripts.Training;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Installers {
    public sealed class ConstellationSearchModuleInstaller : Installer<ConstellationSearchModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IConstellationSearchService>().To<ConstellationSearchService>().AsSingle();
            Container.Bind<IConstellationAimService>().To<ConstellationAimService>().AsSingle();
            Container.BindInterfacesTo<ConstellationAimSystem>().AsSingle();
            Container.BindInterfacesTo<ConstellationMatchSoundSystem>().AsSingle();
            Container.BindInterfacesTo<ConstellationSearchChartSystem>().AsSingle();
            Container.BindInterfacesTo<ConstellationChartWindowSystem>().AsSingle();
            Container.Bind<IConstellationTrainingOrder>().To<RandomConstellationTrainingOrder>().AsSingle();
            Container.BindInterfacesTo<ConstellationCourseService>().AsSingle();
            Container.Bind<IConstellationTrainingService>().To<ConstellationTrainingService>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<ConstellationChartDebugSystem>().AsSingle();
#endif
        }
    }
}
