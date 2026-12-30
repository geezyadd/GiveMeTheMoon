using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // Which rocks a black hole catches: every live, breakable rock its pull touches, if only by the edge.
    public static class DiveBlackHoleRule {
        public static bool IsCaught(DiveAsteroidHealth rock, Vector3 center, float reach) =>
            rock != null && rock.IsAlive && rock.IsUnbreakable == false
            && IsTouched(rock.transform.position, rock.transform.localScale.x, center, reach);

        public static bool IsTouched(Vector3 rock, float size, Vector3 center, float reach) {
            float touching = reach + size * 0.5f;
            return (rock - center).sqrMagnitude <= touching * touching;
        }
    }
}
