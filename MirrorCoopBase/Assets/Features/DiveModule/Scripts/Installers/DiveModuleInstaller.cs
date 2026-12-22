#if UNITY_EDITOR || DEVELOPMENT_BUILD
using Features.DiveModule.Debugging;
#endif
using Features.DiveModule.FarRocks;
using Features.DiveModule.Rest;
using Zenject;

namespace Features.DiveModule.Installers {
    public static class DiveModuleInstaller {
        public static void Install(DiContainer container) {
            container.BindInterfacesTo<DiveFarRockSystem>().AsSingle();
            container.BindInterfacesTo<DiveRockRestSystem>().AsSingle();
            container.BindInterfacesAndSelfTo<DiveRockMaterials>().AsSingle();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            container.BindInterfacesTo<DiveRockPhysicsDebugSystem>().AsSingle();
#endif
        }
    }
}
