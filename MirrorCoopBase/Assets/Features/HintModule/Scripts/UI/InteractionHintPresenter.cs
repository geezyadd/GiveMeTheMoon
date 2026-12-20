using System;
using System.Collections.Generic;
using Features.CameraModule.Scripts.Models;
using Features.GrabModule.Scripts;
using Features.HintModule.Contracts;
using Features.MvpModule;
using UnityEngine;

namespace Features.HintModule.UI {
    // Shows the guide's hints, the hints of what the crosshair is on and of the item in the hand; nothing while a window has the cursor (the shop).
    public sealed class InteractionHintPresenter : PresenterBehaviour<InteractionHintViewBase> {
        private readonly HoveredInteractableModel _hoveredInteractableModel;
        private readonly HeldItemModel _heldItemModel;
        private readonly GuideHintModel _guideHintModel;
        private readonly CursorModel _cursorModel;
        private readonly IHintLineService _hintLineService;
        private readonly List<IHintStateProvider> _hintStateProviders;

        public InteractionHintPresenter(
            HoveredInteractableModel hoveredInteractableModel,
            HeldItemModel heldItemModel,
            GuideHintModel guideHintModel,
            CursorModel cursorModel,
            IHintLineService hintLineService,
            List<IHintStateProvider> hintStateProviders) {
            _hoveredInteractableModel = hoveredInteractableModel;
            _heldItemModel = heldItemModel;
            _guideHintModel = guideHintModel;
            _cursorModel = cursorModel;
            _hintLineService = hintLineService;
            _hintStateProviders = hintStateProviders;
        }

        protected override void OnViewSet() {
            _hoveredInteractableModel.OnHoverChanged += Refresh;
            _heldItemModel.OnItemChanged += Refresh;
            _guideHintModel.OnHintsChanged += Refresh;
            _cursorModel.OnFreeCursorRequestedChanged += Refresh;
            foreach (IHintStateProvider provider in _hintStateProviders)
                provider.OnStateChanged += Refresh;

            Refresh();
        }

        protected override void OnDisposed() {
            _hoveredInteractableModel.OnHoverChanged -= Refresh;
            _heldItemModel.OnItemChanged -= Refresh;
            _guideHintModel.OnHintsChanged -= Refresh;
            _cursorModel.OnFreeCursorRequestedChanged -= Refresh;
            foreach (IHintStateProvider provider in _hintStateProviders)
                provider.OnStateChanged -= Refresh;
        }

        private void Refresh() {
            IReadOnlyList<HintLine> lines = BuildLines();
            View.SetLines(lines);
            bool isShown = lines.Count > 0;
            if (View.IsShown == isShown)
                return;

            if (isShown)
                View.ShowView();
            else
                View.HideView();
        }

        private IReadOnlyList<HintLine> BuildLines() {
            if (_cursorModel.IsFreeCursorRequested)
                return Array.Empty<HintLine>();

            _hoveredInteractableModel.TryGetCurrent(out Component source, out bool isUsable);
            return _hintLineService.Build(_guideHintModel.Hints, InteractionHint.FindFor(source), isUsable,
                InteractionHint.FindFor(_heldItemModel.Item));
        }
    }
}
