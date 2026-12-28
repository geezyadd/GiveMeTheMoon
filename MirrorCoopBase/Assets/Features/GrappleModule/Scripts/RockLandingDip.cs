using UnityEngine;

namespace Features.GrappleModule {
    // How far the hips go down toward the rock as the knees give in on landing, and come up again: the landing clip
    // bends the legs, and with the hips kept at one height it would lift the feet instead. Once per hook, from the moment the body has come down, to its end.
    public sealed class RockLandingDip {
        // The clip is at its lowest at this share of the time.
        private const float LowestShare = 0.35f;

        private double _hook = double.NaN;
        private float _seconds;

        // One physics step; the depth now, metres.
        public float Step(double hook, bool hasComeDown, float depth, float duration, float deltaTime) {
            if (hook.Equals(_hook) == false) {
                if (hasComeDown == false)
                    return 0f;

                _hook = hook;
                _seconds = 0f;
            }

            _seconds += deltaTime;
            float share = Mathf.Clamp01(_seconds / Mathf.Max(duration, 0.01f));
            float bent = share < LowestShare
                ? Mathf.Sin(share / LowestShare * Mathf.PI * 0.5f)
                : 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LowestShare, 1f, share));
            return depth * bent;
        }
    }
}
