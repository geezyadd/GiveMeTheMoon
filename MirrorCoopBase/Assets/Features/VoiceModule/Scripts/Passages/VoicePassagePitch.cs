using System;
using UnityEngine;

namespace Features.VoiceModule.Passages {
    // The pitch of a voice heard across a passage: 1 is unchanged, 2 is an octave higher, 0.5 an octave lower.
    [Serializable]
    public sealed class VoicePassagePitch {
        [Tooltip("The one inside, for who looks into the place: a squeaky toy.")]
        [SerializeField, Range(1f, 2f)] private float _small = 1.6f;
        [Tooltip("Those outside, for the one inside: giants.")]
        [SerializeField, Range(0.5f, 1f)] private float _big = 0.7f;

        public float Of(VoiceSize size) =>
            size switch {
                VoiceSize.Small => _small,
                VoiceSize.Big => _big,
                _ => 1f
            };
    }
}
