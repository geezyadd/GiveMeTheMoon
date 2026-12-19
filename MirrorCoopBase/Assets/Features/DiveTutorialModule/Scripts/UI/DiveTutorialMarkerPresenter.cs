using System.Linq;
using Features.HintModule;
using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    // The marker on the rock the tutorial is about, with the step's lines.
    public sealed class DiveTutorialMarkerPresenter : PresenterBehaviour<DiveTutorialMarkerViewBase> {
        private readonly DiveTutorialMarkerSystem _markerSystem;
        private readonly DiveTutorialModel _model;
        private readonly DiveTutorialConfiguration _configuration;
        private readonly IHintLineService _hintLineService;

        public DiveTutorialMarkerPresenter(DiveTutorialMarkerSystem markerSystem, DiveTutorialModel model,
                                           DiveTutorialConfiguration configuration, IHintLineService hintLineService) {
            _markerSystem = markerSystem;
            _model = model;
            _configuration = configuration;
            _hintLineService = hintLineService;
        }

        protected override void OnViewSet() {
            _markerSystem.OnMarkerChanged += ShowMarker;
            _model.OnStepChanged += ShowLines;
            ShowLines();
            ShowMarker();
        }

        protected override void OnDisposed() {
            _markerSystem.OnMarkerChanged -= ShowMarker;
            _model.OnStepChanged -= ShowLines;
        }

        private void ShowMarker() {
            View.SetMarkerVisible(_markerSystem.IsShown);
            if (_markerSystem.IsShown)
                View.Place(_markerSystem.Placement);
        }

        private void ShowLines() {
            if (_model.Step != DiveTutorialStep.None)
                View.SetLines(_configuration.Get(_model.Step).Hints.Select(_hintLineService.Build).ToArray());
        }
    }
}
