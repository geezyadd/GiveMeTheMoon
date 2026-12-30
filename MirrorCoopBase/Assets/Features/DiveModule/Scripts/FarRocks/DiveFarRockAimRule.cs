using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // Whether a view points at a far rock, or misses it by no more than some degrees.
    public static class DiveFarRockAimRule {
        // How far along the view the rock is, metres.
        public static bool IsAimedAt(Vector3 eye, Vector3 forward, in DiveFarRock rock, float maxDistance, float degrees,
            out float distance) {
            Vector3 way = rock.Position - eye;
            distance = Vector3.Dot(way, forward);
            if (distance <= 0f || distance > maxDistance)
                return false;

            float aside = (way - forward * distance).magnitude;
            return aside <= rock.Size * 0.5f + distance * Mathf.Tan(degrees * Mathf.Deg2Rad);
        }
    }
}
