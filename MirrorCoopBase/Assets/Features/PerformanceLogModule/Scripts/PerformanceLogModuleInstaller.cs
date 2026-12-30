using Zenject;

namespace Features.PerformanceLogModule {
    public sealed class PerformanceLogModuleInstaller : Installer<PerformanceLogModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<PerformanceLog>().AsSingle();
            Container.Bind<ComputerReport>().AsSingle();
            Container.Bind<SettingsReport>().AsSingle();
            Container.Bind<WindowReport>().AsSingle();
            Container.Bind<FrameNumbersReader>().AsSingle();
            Container.Bind<FrameReport>().AsSingle();
            Container.Bind<HitchReport>().AsSingle();
            Container.Bind<SlowdownReport>().AsSingle();
            Container.Bind<SessionSummary>().AsSingle();
            Container.BindInterfacesTo<PerformanceLogSystem>().AsSingle();
        }
    }
}
