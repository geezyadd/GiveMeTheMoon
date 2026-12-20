using UnityEngine;

namespace Features.GrappleModule {
    // How a rope that hooked nothing moves after the shot: out to its length, a moment hanging there, sucked back.
    public static class GrappleMissMotion {
        public static float Seconds(GrappleConfiguration configuration) =>
            configuration.MissFlySeconds + configuration.MissHangSeconds + configuration.MissBackSeconds;

        // How much of its length is out, 0 to 1, this long after the shot.
        public static float Extent(GrappleConfiguration configuration, float age) {
            if (age <= configuration.MissFlySeconds) {
                float left = 1f - Mathf.Clamp01(age / configuration.MissFlySeconds);
                return 1f - left * left;
            }

            float back = BackShare(configuration, age);
            return 1f - back * back;
        }

        // How far along its way back the rope is, 0 to 1; 0 until it starts back.
        public static float BackShare(GrappleConfiguration configuration, float age) =>
            Mathf.Clamp01((age - configuration.MissFlySeconds - configuration.MissHangSeconds) / configuration.MissBackSeconds);
    }
}
