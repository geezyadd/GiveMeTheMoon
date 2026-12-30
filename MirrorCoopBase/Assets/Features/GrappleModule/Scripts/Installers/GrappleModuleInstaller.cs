using Zenject;

namespace Features.GrappleModule.Installers {
    public sealed class GrappleModuleInstaller : Installer<GrappleModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<GrappleRope>().AsSingle();
            Container.BindInterfacesTo<GrappleDeathRelease>().AsSingle();
        }
    }
}
