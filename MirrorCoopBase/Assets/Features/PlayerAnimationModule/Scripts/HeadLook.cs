using UnityEngine;

namespace Features.PlayerAnimationModule {
    // How far the head is turned from the body toward where the player looks: within its limits and softly, but faster
    // than the body comes round, so on a turn the head goes first.
    public sealed class HeadLook {
        private float _yaw;
        private float _pitch;
        private float _weight;

        // Degrees: X down (minus: up), Y to the right.
        public Vector2 Shown => new Vector2(_pitch, _yaw) * _weight;

        // Yaw: the look against the body's facing, plus to the right. Pitch: the look against the horizon, plus down.
        public void Step(float yaw, float pitch, bool isLooking, HeadLookSettings settings, float deltaTime) =>
            Step(yaw, pitch, isLooking, settings, settings.Seconds, deltaTime);

        // The same with a time of its own for up and down.
        public void Step(float yaw, float pitch, bool isLooking, HeadLookSettings settings, float upDownSeconds,
            float deltaTime) {
            float share = Share(settings.Seconds, deltaTime);
            float wantedYaw = Mathf.Clamp(Mathf.DeltaAngle(0f, yaw), -settings.MaxYaw, settings.MaxYaw);
            _yaw = Mathf.Lerp(_yaw, wantedYaw, share);
            _pitch = Mathf.Lerp(_pitch, Mathf.Clamp(pitch, -settings.MaxUp, settings.MaxDown), Share(upDownSeconds, deltaTime));
            _weight = Mathf.MoveTowards(_weight, isLooking ? 1f : 0f,
                settings.FadeSeconds > 0f ? deltaTime / settings.FadeSeconds : 1f);
        }

        private static float Share(float seconds, float deltaTime) =>
            seconds > 0f ? 1f - Mathf.Exp(-deltaTime / seconds) : 1f;
    }
}
