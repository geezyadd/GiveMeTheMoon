using System;
using Features.ScreenShakeModule;
using Features.VfxModule;
using UnityEngine;

namespace Features.PlaneModule {
    [Serializable]
    public sealed class PlaneNearMissSettings {
        [Tooltip("A rock passed closer than this to the plane's hull counts, metres.")]
        [SerializeField, Min(0f)] private float _reach = 7f;
        [Tooltip("The hull seen from behind: half its width and half its height, metres.")]
        [SerializeField] private Vector2 _hull = new(10.6f, 3f);
        [Tooltip("Slower than this nothing is felt, metres a second.")]
        [SerializeField, Min(0f)] private float _fromSpeed = 25f;
        [Tooltip("At most once in this time, seconds.")]
        [SerializeField, Min(0f)] private float _pauseSeconds = 0.45f;
        [Tooltip("The share of the shake and the dust at the far end of the reach; right at the hull they are full.")]
        [SerializeField, Range(0f, 1f)] private float _leastStrength = 0.35f;
        [SerializeField] private ScreenShakeProfile _shake;
        [Tooltip("Dust torn off the rock where the plane passed it.")]
        [SerializeField] private VfxDefinition _dust;

        public float Reach => _reach;
        public Vector2 Hull => _hull;
        public float FromSpeed => _fromSpeed;
        public float PauseSeconds => _pauseSeconds;
        public float LeastStrength => _leastStrength;
        public ScreenShakeProfile Shake => _shake;
        public VfxDefinition Dust => _dust;
    }
}
