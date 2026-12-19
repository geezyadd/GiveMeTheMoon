using UnityEngine;

namespace Features.DiveTutorialModule {
    // A rock out of view is marked at the screen's edge by how far the player has to turn to it, not by its projection:
    // one right behind is to the side, though its projection may be straight above.
    public static class DiveTutorialMarkerProjection {
        private const float MIN_TURN = 0.001f;

        // The screen point is the camera's WorldToScreenPoint of the rock (z below 0: behind the camera); the direction
        // goes from the camera to the rock.
        public static DiveTutorialMarkerPlacement Place(Vector3 screenPoint, Vector3 viewForward, Vector3 direction,
                                                        Vector2 screenSize, float edgeMargin) {
            bool isInside = screenPoint.z > 0f
                            && screenPoint.x >= edgeMargin && screenPoint.x <= screenSize.x - edgeMargin
                            && screenPoint.y >= edgeMargin && screenPoint.y <= screenSize.y - edgeMargin;
            if (isInside)
                return new DiveTutorialMarkerPlacement(screenPoint, true, 0f);

            Vector2 turn = TurnTo(viewForward, direction);
            Vector2 center = screenSize * 0.5f;
            Vector2 reach = center - Vector2.one * edgeMargin;
            float scale = Mathf.Min(reach.x / Mathf.Max(Mathf.Abs(turn.x), MIN_TURN),
                reach.y / Mathf.Max(Mathf.Abs(turn.y), MIN_TURN));
            return new DiveTutorialMarkerPlacement(center + turn * scale, false, Vector2.SignedAngle(Vector2.up, turn));
        }

        // Degrees to the right and up.
        private static Vector2 TurnTo(Vector3 viewForward, Vector3 direction) {
            Vector3 view = Quaternion.LookRotation(viewForward).eulerAngles;
            Vector3 rock = Quaternion.LookRotation(direction).eulerAngles;
            Vector2 turn = new(Mathf.DeltaAngle(view.y, rock.y), -Mathf.DeltaAngle(view.x, rock.x));
            return turn.sqrMagnitude < MIN_TURN ? Vector2.right : turn;
        }
    }
}
