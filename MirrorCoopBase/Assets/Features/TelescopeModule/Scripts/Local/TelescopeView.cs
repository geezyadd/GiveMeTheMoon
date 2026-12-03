using Features.CameraModule.Scripts.Services;
using Features.MvpModule;
using Features.VignetteModule;
using UnityEngine;

namespace Features.TelescopeModule.Local {
    // The view through a telescope: from its eye, round (its vignette), with only the sky in it (the skybox and the sky's
    // layers), so nothing of the world hides a constellation, not even one below the horizon. The HUD with the crosshair
    // is off meanwhile: only the round view and the search's chart are on the screen.
    public sealed class TelescopeView {
        private readonly IGameCameraService _gameCameraService;
        private readonly IVignetteService _vignetteService;
        private readonly TelescopeConfiguration _telescopeConfiguration;
        private readonly HudVisibilityModel _hudVisibilityModel;

        private Camera _camera;
        private int _cullingMaskBefore;

        public bool IsOpen { get; private set; }

        public TelescopeView(IGameCameraService gameCameraService, IVignetteService vignetteService, TelescopeConfiguration telescopeConfiguration,
                             HudVisibilityModel hudVisibilityModel) {
            _gameCameraService = gameCameraService;
            _vignetteService = vignetteService;
            _telescopeConfiguration = telescopeConfiguration;
            _hudVisibilityModel = hudVisibilityModel;
        }

        public void Open(Transform eye) {
            IsOpen = true;
            _vignetteService.Show(VignetteType.Telescope);
            _hudVisibilityModel.SetHidden(this, true);
            _gameCameraService.BeginFixedView(eye);
            _camera = _gameCameraService.OutputCamera;
            if (_camera == null)
                return;

            _cullingMaskBefore = _camera.cullingMask;
            _camera.cullingMask = _telescopeConfiguration.VisibleLayers;
        }

        // The camera may have been rebuilt with its own layers in the meantime (a new session): then there is none to restore.
        public void Close() {
            if (IsOpen == false)
                return;

            IsOpen = false;
            _vignetteService.Show(VignetteType.Default);
            _hudVisibilityModel.SetHidden(this, false);
            if (_camera != null)
                _camera.cullingMask = _cullingMaskBefore;

            _camera = null;
            _gameCameraService.EndFixedView();
        }
    }
}
