using System;
using Features.ScreenShakeModule;
using UnityEngine;

namespace Features.PlaneModule {
    // An armoured plane rams what it flies into: it breaks rocks with its hull, knocks loose things away and slides along what does not break.
    [Serializable]
    public sealed class PlaneRamSettings {
        [Tooltip("Off: the plane has no armour, so rocks wear its wings down and something big kills the pilot.")]
        [SerializeField] private bool _isArmoured;
        [Tooltip("What a hit takes off a rock's health at the usual speed.")]
        [SerializeField, Min(0f)] private float _damage = 600f;
        [Tooltip("And at the full speed of a boost; in between it grows with the speed.")]
        [SerializeField, Min(0f)] private float _boostDamage = 7500f;
        [Tooltip("The same rock takes no second hit for this long, seconds: the plane touches it with several of its colliders at once.")]
        [SerializeField, Min(0f)] private float _againSeconds = 0.25f;
        [Tooltip("The pilot's screen as the plane breaks something.")]
        [SerializeField] private ScreenShakeProfile _breakShake;
        [Tooltip("No second shake for breaking until nothing broke for this long, seconds: a big rock falls apart into more rocks in the plane's way.")]
        [SerializeField, Min(0f)] private float _breakShakePause = 0.6f;
        [Tooltip("What cannot be broken but is not too big flies out of its way.")]
        [SerializeField] private PlaneKnockSettings _knock = new();
        [Tooltip("The pilot's screen as it hits something that does not break.")]
        [SerializeField] private ScreenShakeProfile _hitShake;
        [Tooltip("Then it goes along the surface.")]
        [SerializeField] private PlaneSlideSettings _slide = new();

        public bool IsArmoured => _isArmoured;
        public float AgainSeconds => _againSeconds;
        public ScreenShakeProfile BreakShake => _breakShake;
        public float BreakShakePause => _breakShakePause;
        public PlaneKnockSettings Knock => _knock;
        public ScreenShakeProfile HitShake => _hitShake;
        public PlaneSlideSettings Slide => _slide;

        // The share: 0 at the usual speed, 1 at the boost's.
        public float DamageAt(float boostShare) =>
            Mathf.Lerp(_damage, _boostDamage, boostShare);
    }
}
