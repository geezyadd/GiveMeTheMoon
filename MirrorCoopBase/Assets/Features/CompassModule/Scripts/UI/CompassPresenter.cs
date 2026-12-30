using System.Collections.Generic;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.MvpModule;
using UnityEngine;

namespace Features.CompassModule.UI {
    // Once a frame, right after the camera has moved, puts the targets on the line. Not while the player can only move (a
    // mini-game's level).
    public sealed class CompassPresenter : PresenterBehaviour<CompassViewBase> {
        private readonly CompassTargetFinder _targetFinder;
        private readonly CompassConfiguration _configuration;
        private readonly IGameCameraService _gameCameraService;
        private readonly PlayerActionLockModel _actionLock;
        private readonly List<CompassTarget> _targets = new();
        private readonly List<CompassMark> _marks = new();

        private float _heading;

        public CompassPresenter(CompassTargetFinder targetFinder, CompassConfiguration configuration, IGameCameraService gameCameraService,
                                PlayerActionLockModel actionLock) {
            _targetFinder = targetFinder;
            _configuration = configuration;
            _gameCameraService = gameCameraService;
            _actionLock = actionLock;
        }

        protected override void OnViewSet() {
            _gameCameraService.CameraMoved += Refresh;
            Refresh();
        }

        protected override void OnDisposed() =>
            _gameCameraService.CameraMoved -= Refresh;

        private void Refresh() {
            Camera camera = _gameCameraService.OutputCamera;
            Vector3 player = default;
            bool isShown = camera != null && _actionLock.IsLocked == false && _targetFinder.TryFind(_targets, out player);
            View.SetCompassVisible(isShown);
            if (isShown == false)
                return;

            _heading = CompassRule.Heading(camera.transform.forward, camera.transform.right, _heading);
            _marks.Clear();
            foreach (CompassTarget target in _targets)
                _marks.Add(CompassRule.Mark(target, player, _heading, _configuration));

            View.Show(_heading, _configuration.HalfSpanDegrees, _marks);
        }
    }
}
