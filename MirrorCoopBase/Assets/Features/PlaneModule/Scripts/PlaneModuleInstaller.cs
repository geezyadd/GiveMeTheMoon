using Features.PlaneModule.Yellow.Note;
using Zenject;

namespace Features.PlaneModule {
    // The models are bound in GameCore's DataInstaller, the window in its WindowsModuleInstaller.
    public sealed class PlaneModuleInstaller : Installer<PlaneModuleInstaller> {
        public override void InstallBindings() =>
            Container.BindInterfacesTo<YellowPlaneNoteWindowSystem>().AsSingle();
    }
}
