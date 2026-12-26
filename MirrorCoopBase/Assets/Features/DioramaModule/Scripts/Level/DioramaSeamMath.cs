using UnityEngine;

namespace Features.DioramaModule.Level {
    // A view rarely has the glass's proportions: it is fitted inside the glass, and what is left over of the glass shows
    // a little more of the level than the view does.
    public static class DioramaSeamMath {
        // From here a view of this aspect sees nothing but glass, as much of it as fits.
        public static float ScreenDistance(Vector2 glass, float viewAspect, float fieldOfView) =>
            SeenHeight(glass, viewAspect) * 0.5f / Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);

        public static float PaintFieldOfView(Vector2 glass, float viewAspect, float levelFieldOfView) {
            float half = Mathf.Tan(levelFieldOfView * 0.5f * Mathf.Deg2Rad) * glass.y / SeenHeight(glass, viewAspect);
            return Mathf.Atan(half) * 2f * Mathf.Rad2Deg;
        }

        private static float SeenHeight(Vector2 glass, float viewAspect) =>
            Mathf.Min(glass.y, glass.x / viewAspect);
    }
}
