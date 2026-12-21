using System;
using System.Collections.Generic;
using Features.CameraModule.Scripts.Services;
using Features.DiveTutorialModule.Death;
using Features.DiveTutorialModule.Gathering;
using Features.HintModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.DiveTutorialModule {
    // Once a frame, after the camera moved: where the marked place is on the screen, or at which edge of it, and its
    // lines. The platform the crew gathers on goes first, then the place the player died at, then the tutorial's rock.
    public sealed class DiveTutorialMarkerSystem : ILateTickable {
        private readonly DiveTutorialModel _model;
        private readonly DiveGatheringMarkModel _gatheringMark;
        private readonly DiveDeathMarkModel _deathMark;
        private readonly DiveTutorialConfiguration _configuration;
        private readonly IGameCameraService _gameCameraService;

        public bool IsShown { get; private set; }
        public DiveTutorialMarkerPlacement Placement { get; private set; }
        public IReadOnlyList<HintType> Hints { get; private set; } = Array.Empty<HintType>();

        public event Action OnMarkerChanged;
        public event Action OnHintsChanged;

        public DiveTutorialMarkerSystem(DiveTutorialModel model, DiveGatheringMarkModel gatheringMark,
                                        DiveDeathMarkModel deathMark, DiveTutorialConfiguration configuration,
                                        IGameCameraService gameCameraService) {
            _model = model;
            _gatheringMark = gatheringMark;
            _deathMark = deathMark;
            _configuration = configuration;
            _gameCameraService = gameCameraService;
        }

        public void LateTick() {
            bool wasShown = IsShown;
            Camera camera = _gameCameraService.OutputCamera;
            bool hasTarget = TryGetTarget(out Vector3 target, out IReadOnlyList<HintType> hints);
            IsShown = camera != null && hasTarget;
            if (IsShown) {
                Placement = Place(camera, target);
                SetHints(hints);
            }

            if (IsShown || wasShown)
                OnMarkerChanged?.Invoke();
        }

        private bool TryGetTarget(out Vector3 target, out IReadOnlyList<HintType> hints) {
            target = default;
            hints = _configuration.GatheringHints;
            if (_gatheringMark.Target != null) {
                target = _gatheringMark.Target.position;
                return true;
            }

            if (_deathMark.IsShown) {
                target = _deathMark.Place.GetValueOrDefault();
                hints = Array.Empty<HintType>();
                return true;
            }

            if (_model.Rock == null || _model.Step == DiveTutorialStep.None)
                return false;

            target = _model.Rock.position;
            DiveTutorialStepDefinition step = _configuration.Get(_model.Step);
            hints = step.Hints;
            return step.MarksRock;
        }

        private void SetHints(IReadOnlyList<HintType> hints) {
            if (ReferenceEquals(Hints, hints))
                return;

            Hints = hints;
            OnHintsChanged?.Invoke();
        }

        private DiveTutorialMarkerPlacement Place(Camera camera, Vector3 point) =>
            DiveTutorialMarkerProjection.Place(camera.WorldToScreenPoint(point), camera.transform.forward,
                point - camera.transform.position, new Vector2(Screen.width, Screen.height),
                _configuration.MarkerEdgeMarginShare * Screen.height);
    }
}
