using System;
using System.Collections.Generic;
using Features.CameraModule.Scripts.Services;
using Features.DiveModule;
using Features.DiveTutorialModule.Crewmates;
using Features.DiveTutorialModule.Death;
using Features.DiveTutorialModule.Gathering;
using Features.HintModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.DiveTutorialModule {
    // Once a frame, right after the camera has moved (any earlier and the marker lags a frame behind the view and shakes):
    // where the marked place is on the screen, or at which edge of it, and its lines. A fainted crewmate goes first: they
    // have seconds left; then the platform the crew gathers on, then the place the player died at, then the tutorial's rock,
    // then the cartridge's island, and last a thing to go and get.
    public sealed class DiveTutorialMarkerSystem : IInitializable, IDisposable {
        private readonly DiveTutorialModel _model;
        private readonly DiveGatheringMarkModel _gatheringMark;
        private readonly DiveDeathMarkModel _deathMark;
        private readonly DiveFaintedCrewmateFinder _faintedCrewmates;
        private readonly DiveWantedItemModel _wantedItem;
        private readonly DiveIslandMarkModel _islandMark;
        private readonly DiveTutorialConfiguration _configuration;
        private readonly IGameCameraService _gameCameraService;
        private readonly DiveTutorialMarkerFade _fade = new();

        // 0 hidden, 1 solid.
        public float Visibility => _fade.Visibility;
        public DiveTutorialMarkerIcon Icon => _fade.Shown.Icon;
        public DiveTutorialMarkerPlacement Placement { get; private set; }
        public IReadOnlyList<HintType> Hints { get; private set; } = Array.Empty<HintType>();

        public event Action OnMarkerChanged;
        public event Action OnHintsChanged;

        public DiveTutorialMarkerSystem(DiveTutorialModel model, DiveGatheringMarkModel gatheringMark,
                                        DiveDeathMarkModel deathMark, DiveTutorialConfiguration configuration,
                                        IGameCameraService gameCameraService,
                                        DiveFaintedCrewmateFinder faintedCrewmates, DiveWantedItemModel wantedItem,
                                        DiveIslandMarkModel islandMark) {
            _islandMark = islandMark;
            _wantedItem = wantedItem;
            _faintedCrewmates = faintedCrewmates;
            _model = model;
            _gatheringMark = gatheringMark;
            _deathMark = deathMark;
            _configuration = configuration;
            _gameCameraService = gameCameraService;
        }

        public void Initialize() =>
            _gameCameraService.CameraMoved += OnCameraMoved;

        public void Dispose() =>
            _gameCameraService.CameraMoved -= OnCameraMoved;

        private void OnCameraMoved() {
            Camera camera = _gameCameraService.OutputCamera;
            if (camera == null)
                return;

            bool wasVisible = Visibility > 0f;
            _fade.Step(FindTarget(), _configuration.MarkerFadeSeconds, Time.deltaTime);
            if (Visibility > 0f) {
                Placement = Place(camera, _fade.Shown.Point);
                SetHints(_fade.Shown.Hints);
            }

            if (Visibility > 0f || wasVisible)
                OnMarkerChanged?.Invoke();
        }

        private DiveTutorialMarkerTarget? FindTarget() {
            if (_faintedCrewmates.TryFind(out Vector3 crewmate))
                return new DiveTutorialMarkerTarget(DiveTutorialMarkerSource.FaintedCrewmate, crewmate, Array.Empty<HintType>());

            if (_gatheringMark.Target != null)
                return new DiveTutorialMarkerTarget(DiveTutorialMarkerSource.GatheringPlatform, _gatheringMark.Target.position,
                    _configuration.GatheringHints);

            if (_deathMark.IsShown)
                return new DiveTutorialMarkerTarget(DiveTutorialMarkerSource.DeathPlace, _deathMark.Place.GetValueOrDefault(),
                    Array.Empty<HintType>());

            if (_model.Rock == null || _model.Step == DiveTutorialStep.None)
                return FindIsland() ?? FindWantedItem();

            DiveTutorialStepDefinition step = _configuration.Get(_model.Step);
            return step.MarksRock
                ? new DiveTutorialMarkerTarget(DiveTutorialMarkerSource.TutorialRock, _model.Rock.position, step.Hints)
                : null;
        }

        private DiveTutorialMarkerTarget? FindIsland() =>
            _islandMark.Place.HasValue
                ? new DiveTutorialMarkerTarget(DiveTutorialMarkerSource.Island, _islandMark.Place.Value, Array.Empty<HintType>())
                : null;

        private DiveTutorialMarkerTarget? FindWantedItem() =>
            _wantedItem.Place.HasValue
                ? new DiveTutorialMarkerTarget(DiveTutorialMarkerSource.WantedItem, _wantedItem.Place.Value, Array.Empty<HintType>())
                : null;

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
