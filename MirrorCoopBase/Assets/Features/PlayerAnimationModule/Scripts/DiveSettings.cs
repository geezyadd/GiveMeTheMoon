using System;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // When a body leaving a platform dives and how the dive is shown.
    [Serializable]
    public sealed class DiveSettings {
        [Tooltip("The dives, a random one each time. A clip should end with the body head first or lying along its flight. After changing the list run Tools > Animation > Build Player Animator.")]
        [SerializeField] private ClipPart[] _clips = Array.Empty<ClipPart>();
        [Tooltip("Somersaults only a throw in open space (the backpack's burst) shows, besides the dives above. After changing the list run Tools > Animation > Build Player Animator.")]
        [SerializeField] private ClipPart[] _throwClips = Array.Empty<ClipPart>();
        [Tooltip("Leaving the edge slower than this along the floor, metres per second, is no dive. A sprint is 8.")]
        [SerializeField, Min(0f)] private float _minSpeed = 6f;
        [Tooltip("Off the floor for longer than this, seconds, it no longer starts.")]
        [SerializeField, Min(0f)] private float _maxAirSeconds = 1f;
        [Tooltip("A floor this far under the way ahead, metres, means the body comes down on it: no dive.")]
        [SerializeField, Min(0f)] private float _floorDepth = 5f;
        [Tooltip("How far ahead along the flight that floor is looked for, seconds.")]
        [SerializeField, Min(0f)] private float _floorAheadSeconds = 0.6f;
        [Tooltip("What counts as such a floor.")]
        [SerializeField] private LayerMask _floorMask = ~0;
        [Tooltip("How long a dive takes, seconds; the clip is stretched to it.")]
        [SerializeField, Min(0.1f)] private float _seconds = 0.95f;

        [Tooltip("Out of the dive into the flight, seconds: the body goes over from the clip's end into flying head first.")]
        [SerializeField, Min(0f)] private float _outSmoothSeconds = 0.8f;
        [Tooltip("Through the dive the body faces the way it jumped; then it turns to the look this fast at most, degrees per second.")]
        [SerializeField, Min(1f)] private float _outTurnPerSecond = 200f;

        public ClipPart[] Clips => _clips;
        // Their states come after the dives' ones.
        public ClipPart[] ThrowClips => _throwClips;
        public float MinSpeed => _minSpeed;
        public float MaxAirSeconds => _maxAirSeconds;
        public float FloorDepth => _floorDepth;
        public float FloorAheadSeconds => _floorAheadSeconds;
        public LayerMask FloorMask => _floorMask;
        public float Seconds => _seconds;
        public float OutSmoothSeconds => _outSmoothSeconds;
        public float OutTurnPerSecond => _outTurnPerSecond;
    }
}
