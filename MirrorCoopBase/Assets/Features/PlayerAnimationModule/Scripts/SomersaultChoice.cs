using System.Collections.Generic;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Which somersault a landing shows and from where in its clip. A clip is only shown when there is time for it: sped up no
    // more than its MaxSpeed it has to end at the touchdown; too close to the floor it is our own tuck (0). It starts where it
    // turns the body the way it already is, a flying body is head first as a rule, so it does not have to turn back first.
    public sealed class SomersaultChoice {
        // The clip is over this long before the touchdown, seconds: the feet wait for the floor.
        private const float EndLead = 0.03f;
        // Started later than this share of the clip, too little of it would be left.
        private const float LatestStart = 0.4f;
        private const int Tuck = 0;

        private readonly LandingFlipPick _pick = new();
        private readonly List<int> _fitting = new();

        // 0: our tuck, else the clip of this number, counted from 1.
        public int Shown { get; private set; }

        private float _clipSeconds;
        private float _startSeconds;
        private float _speed;

        // bodyTurn: how the body is turned now, seen from the facing it lands with.
        public void Choose(int flightSeed, IReadOnlyList<ClipPart> clips, float seconds, Quaternion bodyTurn, float maxDegrees) {
            _fitting.Clear();
            _fitting.Add(Tuck);
            for (int i = 0; i < clips.Count; i++) {
                float start = StartOf(clips[i], bodyTurn);
                if (Quaternion.Angle(bodyTurn, clips[i].TurnAt(start)) <= maxDegrees
                    && SpeedFrom(clips[i], start, seconds) <= Mathf.Max(clips[i].MaxSpeed, 1f))
                    _fitting.Add(i + 1);
            }

            Shown = _pick.Next(flightSeed, _fitting);
            if (Shown == Tuck)
                return;

            ClipPart clip = clips[Shown - 1];
            _clipSeconds = clip.Seconds;
            _startSeconds = StartOf(clip, bodyTurn);
            _speed = SpeedFrom(clip, _startSeconds, seconds);
        }

        // Where the shown clip is, 0 to 1, this long into the somersault.
        public float ClipShare(float elapsedSeconds) =>
            Mathf.Clamp01((_startSeconds + elapsedSeconds * _speed) / _clipSeconds);

        private static float SpeedFrom(ClipPart clip, float start, float seconds) =>
            (clip.Seconds - start) / Mathf.Max(seconds - EndLead, 0.01f);

        // In the first part of the clip, where it turns the body closest to how it is.
        private static float StartOf(ClipPart clip, Quaternion bodyTurn) {
            float best = 0f;
            float bestAngle = float.MaxValue;
            for (float at = 0f; at <= clip.Seconds * LatestStart; at += ClipPart.TurnStep) {
                float angle = Quaternion.Angle(bodyTurn, clip.TurnAt(at));
                if (angle >= bestAngle)
                    continue;

                bestAngle = angle;
                best = at;
            }

            return best;
        }
    }
}
