using System.Collections.Generic;
using Features.MvpModule;

namespace Features.HintModule.UI {
    public abstract class InteractionHintViewBase : ViewBehaviour {
        public abstract void SetLines(IReadOnlyList<HintLine> lines);
    }
}
