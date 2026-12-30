#if UNITY_EDITOR || DEVELOPMENT_BUILD
using Features.DiveModule.Debugging;
#endif
using Features.DiveModule.Cracking;
using Features.DiveModule.FarRocks;
using Features.DiveModule.Pooling;
using Features.DiveModule.Rest;
using Zenject;

namespace Features.DiveModule.Installers {
    public static class DiveModuleInstaller {
        public static void Install(DiContainer container) {
            container.BindInterfacesTo<DiveFarRockSystem>().AsSingle();
            container.BindInterfacesTo<DiveRockRestSystem>().AsSingle();
            container.BindInterfacesAndSelfTo<DiveRockMaterials>().AsSingle();
            container.BindInterfacesTo<DiveRockBreakWarmUp>().AsSingle();
            container.Bind<DiveRockPool>().AsSingle();
            container.Bind<DiveCrystalDrawer>().AsSingle();
            container.Bind<DiveCrystalFlightPool>().AsSingle();
            container.BindInterfacesAndSelfTo<DiveRockBreakQueue>().AsSingle();
            container.Bind<DiveCrackSteps>().AsSingle();
            container.Bind<Continuation.DiveFieldCapture>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            container.BindInterfacesTo<DiveRockPhysicsDebugSystem>().AsSingle();
            container.Bind<DiveExtraRocks>().AsSingle();
            container.BindInterfacesTo<DiveManyRocksDebugSystem>().AsSingle();
            container.Bind<DiveSectorRocks>().AsSingle();
            container.Bind<DiveSectorJump>().AsSingle();
            container.BindInterfacesTo<DiveSectorClearedDebugSystem>().AsSingle();
            container.BindInterfacesTo<DiveCrackStepsDebugSystem>().AsSingle();
            container.BindInterfacesTo<DiveBackdropLightDebugSystem>().AsSingle();
#endif
        }
    }
}
