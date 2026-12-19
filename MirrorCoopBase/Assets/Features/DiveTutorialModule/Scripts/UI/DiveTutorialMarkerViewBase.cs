using System.Collections.Generic;
using Features.HintModule;
using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    public abstract class DiveTutorialMarkerViewBase : ViewBehaviour {
        public abstract void SetMarkerVisible(bool isVisible);
        public abstract void Place(DiveTutorialMarkerPlacement placement);
        public abstract void SetLines(IReadOnlyList<HintLine> lines);
    }
}
