using System.Collections.Generic;
using Features.HintModule;
using Features.MvpModule;

namespace Features.DiveTutorialModule.UI {
    public abstract class DiveTutorialMarkerViewBase : ViewBehaviour {
        // 0 hidden, 1 solid.
        public abstract void SetVisibility(float visibility);
        public abstract void SetIcon(DiveTutorialMarkerIcon icon);
        public abstract void Place(DiveTutorialMarkerPlacement placement);
        public abstract void SetLines(IReadOnlyList<HintLine> lines);
    }
}
