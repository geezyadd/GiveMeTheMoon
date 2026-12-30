using System.Collections.Generic;
using Features.MvpModule;

namespace Features.CompassModule.UI {
    public abstract class CompassViewBase : ViewBehaviour {
        public abstract void SetCompassVisible(bool isVisible);
        public abstract void Show(float heading, float halfSpanDegrees, IReadOnlyList<CompassMark> marks);
    }
}
