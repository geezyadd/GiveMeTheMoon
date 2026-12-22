using Features.DiveModule.Rest;
using Zenject;

namespace Features.DiveModule.Installers {
    public static class DiveModuleInstaller {
        public static void Install(DiContainer container) {
            container.BindInterfacesTo<DiveRockRestSystem>().AsSingle();
            container.BindInterfacesAndSelfTo<DiveRockMaterials>().AsSingle();
        }
    }
}
