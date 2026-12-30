using System.Linq;
using Features.HintModule;
using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    // The marker on the place the player is sent to, with its lines.
    public sealed class DiveTutorialMarkerPresenter : PresenterBehaviour<DiveTutorialMarkerViewBase> {
        private readonly DiveTutorialMarkerSystem _markerSystem;
        private readonly IHintLineService _hintLineService;

        public DiveTutorialMarkerPresenter(DiveTutorialMarkerSystem markerSystem, IHintLineService hintLineService) {
            _markerSystem = markerSystem;
            _hintLineService = hintLineService;
        }

        protected override void OnViewSet() {
            _markerSystem.OnMarkerChanged += ShowMarker;
            _markerSystem.OnHintsChanged += ShowLines;
            ShowLines();
            ShowMarker();
        }

        protected override void OnDisposed() {
            _markerSystem.OnMarkerChanged -= ShowMarker;
            _markerSystem.OnHintsChanged -= ShowLines;
        }

        private void ShowMarker() {
            View.SetVisibility(_markerSystem.Visibility);
            if (_markerSystem.Visibility <= 0f)
                return;

            View.SetIcon(_markerSystem.Icon);
            View.Place(_markerSystem.Placement);
        }

        private void ShowLines() =>
            View.SetLines(_markerSystem.Hints.Select(_hintLineService.Build).ToArray());
    }
}
