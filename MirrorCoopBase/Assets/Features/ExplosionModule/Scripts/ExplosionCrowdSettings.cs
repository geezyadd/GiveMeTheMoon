using System;
using UnityEngine;

namespace Features.ExplosionModule {
    // How many explosions going off together sound: their sounds add up, and a dozen at full volume is only noise.
    [Serializable]
    public sealed class ExplosionCrowdSettings {
        [Tooltip("How loud an explosion alone is; 1 as its event is mixed.")]
        [SerializeField, Range(0f, 1f)] private float _volume = 0.45f;
        [Tooltip("An explosion counts as one of the crowd for this long after it went off, seconds.")]
        [SerializeField, Min(0f)] private float _seconds = 1.2f;
        [Tooltip("One this much nearer than another, as a share of the other's distance, does not count it: it is heard over it.")]
        [SerializeField, Range(0f, 1f)] private float _nearerShare = 0.6f;
        [Tooltip("Each explosion that is already there makes the next one this much quieter, a share of its volume.")]
        [SerializeField, Range(0f, 1f)] private float _nextShare = 0.6f;
        [Tooltip("With this many of them there the next one is not heard at all.")]
        [SerializeField, Min(1)] private int _most = 4;

        public float Volume => _volume;
        public float Seconds => _seconds;
        public float NearerShare => _nearerShare;
        public float NextShare => _nextShare;
        public int Most => _most;
    }
}
