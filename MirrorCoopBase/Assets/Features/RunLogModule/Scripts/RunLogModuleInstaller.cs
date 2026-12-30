using Zenject;

namespace Features.RunLogModule {
    public sealed class RunLogModuleInstaller : Installer<RunLogModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<RunLogFile>().AsSingle();
            Container.Bind<RunLogCounters>().AsSingle();
            Container.Bind<RunLogProblemTally>().AsSingle();
            Container.Bind<RunLogErrors>().AsSingle();
            Container.Bind<RunLogPlayerWatchFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<RunLog>().AsSingle();
            Container.Bind<RunLogHeader>().AsSingle();
            Container.BindInterfacesTo<RunLogRecorder>().AsSingle();
            Container.BindInterfacesTo<RunLogClientRecorder>().AsSingle();
            Container.BindInterfacesTo<LaunchLogKeeper>().AsSingle();
        }
    }
}
