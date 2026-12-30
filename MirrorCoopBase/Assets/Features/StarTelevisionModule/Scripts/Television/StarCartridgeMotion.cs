using System;
using UnityEngine;

namespace Features.StarTelevisionModule.Television {
    // The cartridge's way out of the television, in the glass's frame (metres, z out of the screen): it hangs behind the
    // glass, turns flat as it comes up to it, slides out edge first, its cover up, and falls on its back, where it bounces a
    // little.
    [Serializable]
    public sealed class StarCartridgeMotion {
        [Tooltip("How deep behind the glass it hangs, metres.")]
        [SerializeField, Min(0f)] private float _depth = 0.7f;
        [Tooltip("Half its height: its edge touches the glass with the middle this far behind it, metres.")]
        [SerializeField, Min(0f)] private float _halfHeight = 0.42f;
        [SerializeField, Min(0.01f)] private float _approachSeconds = 0.6f;
        [SerializeField, Min(0.01f)] private float _squeezeSeconds = 1.6f;
        [Tooltip("Its middle this far in front of the glass is out and falls, metres.")]
        [SerializeField, Min(0f)] private float _outDistance = 0.5f;
        [Tooltip("How far its front edge hangs down by then, degrees.")]
        [SerializeField, Range(0f, 60f)] private float _outTilt = 14f;
        [SerializeField, Min(0.01f)] private float _fallSeconds = 0.55f;
        [SerializeField, Min(0.01f)] private float _bounceSeconds = 0.35f;
        [SerializeField, Min(0f)] private float _bounceHeight = 0.18f;
        [Tooltip("It lies there this long before anybody can take it, seconds.")]
        [SerializeField, Min(0f)] private float _restSeconds = 0.7f;

        public float TouchSeconds => _approachSeconds;
        public float OutSeconds => _approachSeconds + _squeezeSeconds;
        public float LandSeconds => OutSeconds + _fallSeconds;
        public float DurationSeconds => LandSeconds + _bounceSeconds * 1.5f + _restSeconds;

        // Not asked for yet.
        public Pose Hang(float time) =>
            new(new Vector3(0f, 0.04f * Mathf.Sin(time * 1.3f), -_depth), Quaternion.Euler(6f * Mathf.Sin(time * 0.9f), 24f * Mathf.Sin(time * 0.7f), 0f));

        public Pose Sample(Pose from, Pose landing, float seconds) {
            Pose touching = new(new Vector3(0f, 0f, -_halfHeight), Flat(0f));
            if (seconds < _approachSeconds) {
                float way = Mathf.SmoothStep(0f, 1f, seconds / _approachSeconds);
                return new Pose(Vector3.Lerp(from.position, touching.position, way), Quaternion.Slerp(from.rotation, touching.rotation, way));
            }

            if (seconds < OutSeconds)
                return Squeeze((seconds - _approachSeconds) / _squeezeSeconds);

            return Fall(Squeeze(1f), landing, seconds - OutSeconds);
        }

        // Three pushes, each a little further, wriggling between them.
        private Pose Squeeze(float share) {
            float pushes = share * 3f;
            float way = (Mathf.Floor(pushes) + Mathf.SmoothStep(0f, 1f, pushes - Mathf.Floor(pushes))) / 3f;
            float wriggle = Mathf.Sin(share * Mathf.PI) * Mathf.Sin(share * 20f);
            return new Pose(new Vector3(0f, -0.02f * share, Mathf.Lerp(-_halfHeight, _outDistance, way)),
                Quaternion.Euler(0f, 5f * wriggle, 4f * wriggle) * Flat(_outTilt * share * share * share));
        }

        // The cover up, the lower edge out of the screen and down by the tilt.
        private static Quaternion Flat(float tilt) =>
            Quaternion.Euler(tilt - 90f, 0f, 0f);

        private Pose Fall(Pose from, Pose landing, float seconds) {
            float way = Mathf.Clamp01(seconds / _fallSeconds);
            Vector3 place = Vector3.Lerp(from.position, landing.position, way);
            place.y = Mathf.Lerp(from.position.y, landing.position.y, way * way) + Bounce(seconds - _fallSeconds);
            return new Pose(place, Quaternion.Slerp(from.rotation, landing.rotation, way * way));
        }

        // One bounce and a small one after it.
        private float Bounce(float seconds) {
            if (seconds <= 0f)
                return 0f;
            if (seconds < _bounceSeconds)
                return _bounceHeight * Arc(seconds / _bounceSeconds);

            float second = (seconds - _bounceSeconds) / (_bounceSeconds * 0.5f);
            return second < 1f ? _bounceHeight * 0.25f * Arc(second) : 0f;
        }

        private static float Arc(float share) =>
            4f * share * (1f - share);
    }
}
