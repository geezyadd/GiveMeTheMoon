using Zenject;

namespace Features.ConfirmDialogModule {
    // The confirm dialog's service and its Esc; the window is bound in GameCore's WindowsModuleInstaller.
    public sealed class ConfirmDialogModuleInstaller : Installer<ConfirmDialogModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<IConfirmDialogService>().To<ConfirmDialogService>().AsSingle();
            Container.BindInterfacesTo<ConfirmDialogEscapeSystem>().AsSingle();
        }
    }
}
