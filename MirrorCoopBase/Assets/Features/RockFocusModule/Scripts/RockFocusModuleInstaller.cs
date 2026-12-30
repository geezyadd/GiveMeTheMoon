using Zenject;

namespace Features.RockFocusModule {
    public sealed class RockFocusModuleInstaller : Installer<RockFocusModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<FocusedRock>().AsSingle();
            Container.BindInterfacesAndSelfTo<DrillingWatch>().AsSingle();
            Container.BindInterfacesAndSelfTo<RockFocusVolume>().AsSingle();
            Container.BindInterfacesTo<RockFocusSystem>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Container.BindInterfacesTo<RockFocusDebugSystem>().AsSingle();
#endif
        }
    }
}
