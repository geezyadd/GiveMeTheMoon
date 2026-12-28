using System;
using UnityEngine;

namespace Features.PlaneModule {
    // What is seen of a plane blowing up.
    [Serializable]
    public sealed class PlaneBurstSettings {
        [Tooltip("The fire and the smoke; it flies on with the plane.")]
        [SerializeField] private PlaneBlast _blast;
        [Tooltip("The share of the plane's speed the fire flies on with.")]
        [SerializeField, Range(0f, 1f)] private float _blastSpeedShare = 0.5f;
        [Tooltip("And loses it this fast, a share a second.")]
        [SerializeField, Min(0f)] private float _blastSlowDown = 1.2f;
        [Tooltip("The pieces of the fuselage.")]
        [SerializeField] private PlaneWreck _wreck;
        [Tooltip("How fast the pieces fly apart, metres a second.")]
        [SerializeField, Min(0f)] private float _wreckThrowSpeed = 14f;
        [Tooltip("How fast they tumble, degrees a second.")]
        [SerializeField, Min(0f)] private float _wreckTumbleDegrees = 170f;
        [Header("The first moment")]
        [Tooltip("The fire, the pieces and the wings begin slowed down to this share of their pace. Only the picture is: the game goes on.")]
        [SerializeField, Range(0.05f, 1f)] private float _slowShare = 0.2f;
        [Tooltip("They come to their full pace over this time, seconds. 0: no slow moment.")]
        [SerializeField, Min(0f)] private float _slowSeconds = 0.35f;

        public PlaneBlast Blast => _blast;
        public float BlastSpeedShare => _blastSpeedShare;
        public float BlastSlowDown => _blastSlowDown;
        public PlaneWreck Wreck => _wreck;
        public float WreckThrowSpeed => _wreckThrowSpeed;
        public float WreckTumbleDegrees => _wreckTumbleDegrees;
        public float SlowShare => _slowShare;
        public float SlowSeconds => _slowSeconds;
    }
}
