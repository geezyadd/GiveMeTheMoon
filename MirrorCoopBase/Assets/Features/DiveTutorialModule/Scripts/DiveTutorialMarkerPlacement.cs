using UnityEngine;

namespace Features.DiveTutorialModule {
    // Where the rock's marker goes on the screen, pixels: over the rock, or at the screen's edge with an arrow that
    // points the way to turn (degrees from up, counterclockwise).
    public readonly struct DiveTutorialMarkerPlacement {
        public Vector2 ScreenPosition { get; }
        public bool IsOnScreen { get; }
        public float ArrowDegrees { get; }

        public DiveTutorialMarkerPlacement(Vector2 screenPosition, bool isOnScreen, float arrowDegrees) {
            ScreenPosition = screenPosition;
            IsOnScreen = isOnScreen;
            ArrowDegrees = arrowDegrees;
        }
    }
}
