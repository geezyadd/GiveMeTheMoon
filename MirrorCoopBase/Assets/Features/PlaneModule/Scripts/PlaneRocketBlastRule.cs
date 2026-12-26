using UnityEngine;

namespace Features.PlaneModule {
    // How much of a rocket's damage a rock takes: all of it at its surface, none at the blast's edge. A rock is taken as a
    // ball of its size.
    public static class PlaneRocketBlastRule {
        public static float DamageShare(Vector3 blast, Vector3 rockCenter, float rockSize, float radius) {
            float toSurface = Mathf.Max(Vector3.Distance(blast, rockCenter) - rockSize * 0.5f, 0f);
            return Mathf.Clamp01(1f - toSurface / radius);
        }
    }
}
