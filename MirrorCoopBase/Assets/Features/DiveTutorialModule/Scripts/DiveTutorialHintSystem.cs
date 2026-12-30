using System;
using Features.HintModule.Contracts;
using Zenject;

namespace Features.DiveTutorialModule {
    // Puts the lines of a step with no marked rock among the hints in the corner.
    public sealed class DiveTutorialHintSystem : IInitializable, IDisposable {
        private readonly DiveTutorialModel _model;
        private readonly DiveTutorialConfiguration _configuration;
        private readonly GuideHintModel _guideHintModel;

        public DiveTutorialHintSystem(DiveTutorialModel model, DiveTutorialConfiguration configuration,
                                      GuideHintModel guideHintModel) {
            _model = model;
            _configuration = configuration;
            _guideHintModel = guideHintModel;
        }

        public void Initialize() =>
            _model.OnStepChanged += ShowStep;

        public void Dispose() =>
            _model.OnStepChanged -= ShowStep;

        private void ShowStep() {
            bool isInCorner = _model.Step != DiveTutorialStep.None && _configuration.Get(_model.Step).MarksRock == false;
            _guideHintModel.SetHints(isInCorner ? _configuration.Get(_model.Step).Hints : Array.Empty<HintType>());
        }
    }
}
