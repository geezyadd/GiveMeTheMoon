using System;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // How the head turns to where the player looks.
    [Serializable]
    public struct HeadLookSettings {
        [Tooltip("How far the head turns to the side at most, degrees. The head's joint lets it turn 50.")]
        [Range(0f, 90f)] public float MaxYaw;
        [Tooltip("How far the head tips back at most, degrees. The head's joint lets it tip 40.")]
        [Range(0f, 90f)] public float MaxUp;
        [Tooltip("How far the head bends down at most, degrees. The head's joint lets it bend 50.")]
        [Range(0f, 90f)] public float MaxDown;
        [Tooltip("The share of the turn the neck takes, the head turns the rest.")]
        [Range(0f, 1f)] public float NeckShare;
        [Tooltip("The head closes most of the gap to the look in this time, seconds. Shorter than the body's turn, so the head goes first.")]
        [Min(0f)] public float Seconds;
        [Tooltip("The same up and down for a body adrift in open space, seconds: there the head nods slower than it turns.")]
        [Min(0f)] public float WeightlessUpDownSeconds;
        [Tooltip("How long the head takes to leave the look and come back to it (a flight, an emote), seconds.")]
        [Min(0f)] public float FadeSeconds;
    }
}
