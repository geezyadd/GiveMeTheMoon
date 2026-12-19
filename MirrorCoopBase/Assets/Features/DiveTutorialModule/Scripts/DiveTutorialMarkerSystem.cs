using System;
using Features.CameraModule.Scripts.Services;
using UnityEngine;
using Zenject;

namespace Features.DiveTutorialModule {
    // Once a frame, after the camera moved: where the marked rock is on the screen, or at which edge of it.
    public sealed class DiveTutorialMarkerSystem : ILateTickable {
        private readonly DiveTutorialModel _model;
        private readonly DiveTutorialConfiguration _configuration;
        private readonly IGameCameraService _gameCameraService;

        public bool IsShown { get; private set; }
        public DiveTutorialMarkerPlacement Placement { get; private set; }

        public event Action OnMarkerChanged;

        public DiveTutorialMarkerSystem(DiveTutorialModel model, DiveTutorialConfiguration configuration,
                                        IGameCameraService gameCameraService) {
            _model = model;
            _configuration = configuration;
            _gameCameraService = gameCameraService;
        }

        public void LateTick() {
            bool wasShown = IsShown;
            Camera camera = _gameCameraService.OutputCamera;
            IsShown = camera != null && _model.Rock != null && _model.Step != DiveTutorialStep.None
                      && _configuration.Get(_model.Step).MarksRock;
            if (IsShown)
                Placement = Place(camera, _model.Rock.position);

            if (IsShown || wasShown)
                OnMarkerChanged?.Invoke();
        }

        private DiveTutorialMarkerPlacement Place(Camera camera, Vector3 rock) =>
            DiveTutorialMarkerProjection.Place(camera.WorldToScreenPoint(rock), camera.transform.forward,
                rock - camera.transform.position, new Vector2(Screen.width, Screen.height),
                _configuration.MarkerEdgeMarginShare * Screen.height);
    }
}
