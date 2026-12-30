using System.Collections.Generic;
using Features.MvpModule;
using UnityEngine;

namespace Features.HintModule.UI {
    public abstract class InteractionHintViewBase : ViewBehaviour {
        public abstract void SetLines(IReadOnlyList<HintLine> lines);

        // Those by a thing in the world.
        public abstract void SetPlacedLines(IReadOnlyList<HintLine> lines);

        // Where that thing is on the screen, pixels; null: behind the camera.
        public abstract void MovePlacedLines(Vector2? screenPoint);
    }
}
