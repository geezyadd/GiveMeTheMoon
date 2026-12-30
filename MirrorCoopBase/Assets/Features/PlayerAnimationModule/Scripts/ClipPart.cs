using System;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // The part of a clip a landing uses. The clip turns the body itself; where the body goes stays the game's.
    [Serializable]
    public struct ClipPart {
        public AnimationClip Clip;
        [Tooltip("Where the used part starts in the clip, seconds: a run or a push off before it is cut off.")]
        [Min(0f)] public float StartSeconds;
        [Tooltip("Where the used part ends, seconds: what comes after it is cut off.")]
        [Min(0f)] public float EndSeconds;
        [Tooltip("A somersault: how many times faster than its own speed the clip may go. With less time than that before the floor it is not shown.")]
        [Min(0f)] public float MaxSpeed;
        // How the clip turns the body, every TurnStep seconds of the part. Written when the animator is built.
        [HideInInspector] public Quaternion[] Turns;

        public const float TurnStep = 0.05f;

        public readonly float Seconds => EndSeconds - StartSeconds;

        public readonly Quaternion TurnAt(float seconds) =>
            Turns == null || Turns.Length == 0
                ? Quaternion.identity
                : Turns[Mathf.Clamp(Mathf.RoundToInt(seconds / TurnStep), 0, Turns.Length - 1)];
    }
}
