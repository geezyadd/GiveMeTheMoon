using System;
using System.Collections.Generic;
using System.Linq;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.GrabModule.Scripts;
using Features.HintModule.Contracts;
using Features.MvpModule;
using UnityEngine;

namespace Features.HintModule.UI {
    // Shows the guide's hints, what the player can do in flight, the hints of what the crosshair is on and of the item in the hand; nothing while a window has the cursor (the shop).
    // A hint the catalog has by the object is shown there (InteractionHint.Place), the rest are in the corner.
    public sealed class InteractionHintPresenter : PresenterBehaviour<InteractionHintViewBase> {
        private readonly HoveredInteractableModel _hoveredInteractableModel;
        private readonly HeldItemModel _heldItemModel;
        private readonly GuideHintModel _guideHintModel;
        private readonly FlightHintModel _flightHintModel;
        private readonly CursorModel _cursorModel;
        private readonly IHintLineService _hintLineService;
        private readonly List<IHintStateProvider> _hintStateProviders;
        private readonly IGameCameraService _cameras;

        private Transform _place;

        public InteractionHintPresenter(
            HoveredInteractableModel hoveredInteractableModel,
            HeldItemModel heldItemModel,
            GuideHintModel guideHintModel,
            FlightHintModel flightHintModel,
            CursorModel cursorModel,
            IHintLineService hintLineService,
            List<IHintStateProvider> hintStateProviders,
            IGameCameraService cameras) {
            _hoveredInteractableModel = hoveredInteractableModel;
            _heldItemModel = heldItemModel;
            _guideHintModel = guideHintModel;
            _flightHintModel = flightHintModel;
            _cursorModel = cursorModel;
            _hintLineService = hintLineService;
            _hintStateProviders = hintStateProviders;
            _cameras = cameras;
        }

        protected override void OnViewSet() {
            _hoveredInteractableModel.OnHoverChanged += Refresh;
            _heldItemModel.OnItemChanged += Refresh;
            _guideHintModel.OnHintsChanged += Refresh;
            _flightHintModel.OnHintsChanged += Refresh;
            _cursorModel.OnFreeCursorRequestedChanged += Refresh;
            _cameras.CameraMoved += MovePlacedLines;
            foreach (IHintStateProvider provider in _hintStateProviders)
                provider.OnStateChanged += Refresh;

            Refresh();
        }

        protected override void OnDisposed() {
            _hoveredInteractableModel.OnHoverChanged -= Refresh;
            _heldItemModel.OnItemChanged -= Refresh;
            _guideHintModel.OnHintsChanged -= Refresh;
            _flightHintModel.OnHintsChanged -= Refresh;
            _cursorModel.OnFreeCursorRequestedChanged -= Refresh;
            _cameras.CameraMoved -= MovePlacedLines;
            foreach (IHintStateProvider provider in _hintStateProviders)
                provider.OnStateChanged -= Refresh;
        }

        private void Refresh() {
            bool isShown = _cursorModel.IsFreeCursorRequested ? ShowNothing() : ShowLines();
            MovePlacedLines();
            if (View.IsShown == isShown)
                return;

            if (isShown)
                View.ShowView();
            else
                View.HideView();
        }

        private bool ShowNothing() {
            _place = null;
            View.SetLines(Array.Empty<HintLine>());
            View.SetPlacedLines(Array.Empty<HintLine>());
            return false;
        }

        private bool ShowLines() {
            _hoveredInteractableModel.TryGetCurrent(out Component source, out bool isUsable);
            InteractionHint hovered = InteractionHint.FindFor(source);
            _place = hovered != null ? hovered.Place : null;

            IReadOnlyList<HintType> first = _flightHintModel.Hints.Count == 0
                ? _guideHintModel.Hints
                : _guideHintModel.Hints.Concat(_flightHintModel.Hints).ToArray();
            IReadOnlyList<HintLine> lines = _hintLineService.Build(first, hovered, isUsable, InteractionHint.FindFor(_heldItemModel.Item));
            View.SetLines(lines.Where(line => IsPlaced(line) == false).ToArray());
            View.SetPlacedLines(lines.Where(IsPlaced).ToArray());
            return lines.Count > 0;
        }

        private bool IsPlaced(HintLine line) =>
            _place != null && line.Spot == HintSpot.ByObject;

        private void MovePlacedLines() {
            Camera camera = _cameras.OutputCamera;
            if (_place == null || camera == null)
                return;

            Vector3 point = camera.WorldToScreenPoint(_place.position);
            View.MovePlacedLines(point.z > 0f ? (Vector2)point : null);
        }
    }
}
