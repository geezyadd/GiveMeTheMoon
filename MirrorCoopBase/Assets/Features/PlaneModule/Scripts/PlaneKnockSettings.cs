using System;
using Features.VfxModule;
using UnityEngine;

namespace Features.PlaneModule {
    // How an armoured plane knocks a loose thing that cannot be broken (a grey rock, a prop) out of its way.
    [Serializable]
    public sealed class PlaneKnockSettings {
        [Tooltip("Such a thing up to this size, metres, is knocked away; along a bigger one the plane slides.")]
        [SerializeField, Min(0f)] private float _maxSize = 16f;
        [Tooltip("How fast it flies off ahead, as a share of the plane's speed: over 1, or the plane runs into it again.")]
        [SerializeField, Min(0f)] private float _aheadShare = 1.25f;
        [Tooltip("And how fast to the side, out of the plane's way.")]
        [SerializeField, Min(0f)] private float _sideShare = 0.5f;
        [Tooltip("How fast it tumbles, degrees a second.")]
        [SerializeField, Min(0f)] private float _spinDegreesPerSecond = 300f;
        [Tooltip("The plane does not touch it again for this long, seconds.")]
        [SerializeField, Min(0.1f)] private float _untouchedSeconds = 1f;
        [Tooltip("Played on every peer where it was hit.")]
        [SerializeField] private VfxDefinition _effect;
        [Tooltip("The effect's scale for each metre of the thing.")]
        [SerializeField, Min(0f)] private float _effectScalePerMeter = 1f;

        public float MaxSize => _maxSize;
        public float AheadShare => _aheadShare;
        public float SideShare => _sideShare;
        public float SpinDegreesPerSecond => _spinDegreesPerSecond;
        public float UntouchedSeconds => _untouchedSeconds;
        public VfxDefinition Effect => _effect;
        public float EffectScalePerMeter => _effectScalePerMeter;
    }
}
