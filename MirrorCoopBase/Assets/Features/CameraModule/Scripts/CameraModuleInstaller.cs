using Features.CameraModule.Contracts;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CameraModule.Scripts.Settings;
using Features.CameraModule.Scripts.Shake;
using Features.CameraModule.Scripts.ViewMotion;
using Features.GameCoreModule.Contracts;
using Zenject;

namespace Features.CameraModule.Scripts {
    public sealed class CameraModuleInstaller : Installer<CameraModuleInstaller> {
        public override void InstallBindings() {
            Container.Bind<CursorModel>().AsSingle();
            Container.Bind<CameraLookLockModel>().AsSingle();
            Container.Bind<CameraLookTarget>().AsSingle();
            Container.Bind<CameraViewMotion>().AsSingle();
            Container.BindInterfacesTo<GameCameraService>().AsSingle();
            Container.BindInterfacesTo<CameraLookDriver>().AsSingle();
            Container.BindInterfacesTo<CameraSwitchBinder>().AsSingle();
            Container.Bind<ILocalViewpointSource>().To<CameraViewpointSource>().AsSingle();
            Container.Bind<ILocalViewDirectionSource>().To<CameraViewDirectionSource>().AsSingle();
            Container.Bind<ICameraShakeService>().To<CameraShakeService>().AsSingle();
            Container.Bind<ICameraShakeSampler>().To<CameraShakeSampler>().AsSingle();
            Container.BindInterfacesTo<CameraShakeSystem>().AsSingle();
            Container.BindInterfacesTo<CameraKickSystem>().AsSingle();
            Container.BindInterfacesTo<CameraFieldOfViewSystem>().AsSingle();
            Container.BindInterfacesTo<CameraSpeedWidening>().AsSingle();
            Container.BindInterfacesTo<SpeedLines.CameraSpeedLines>().AsSingle();
            Container.BindInterfacesTo<ViewFade.CameraViewFade>().AsSingle();
            Container.BindInterfacesTo<CameraLookSettingsApplier>().AsSingle();
            Container.BindInterfacesTo<CameraFieldOfViewSettingApplier>().AsSingle();
            Container.BindInterfacesTo<CameraShakeStrengthSettingApplier>().AsSingle();
            Container.BindInterfacesTo<FreeCameraSystem>().AsSingle();
        }
    }
}
