using Features.VfxModule;
using UnityEngine;

namespace Features.DiveModule.Veins {
    // How the veins of the big rocks break and shine. How many a rock has is in its size class.
    [CreateAssetMenu(fileName = "DiveRockVeinConfiguration", menuName = "Dive/Rock Vein Configuration")]
    public sealed class DiveRockVeinConfiguration : ScriptableObject {
        [Header("Breaking")]
        [Tooltip("How many times faster a rock breaks by its veins than by its plain stone.")]
        [SerializeField, Min(1f)] private float _damageMultiplier = 4f;
        [Tooltip("A hit this near a vein strikes it, a share of the rock's size.")]
        [SerializeField, Range(0.01f, 0.5f)] private float _hitReachShare = 0.25f;

        [Header("Light")]
        [Tooltip("The rock's light shafts this near a vein are its light, a share of the rock's size.")]
        [SerializeField, Range(0.01f, 0.5f)] private float _lightReachShare = 0.16f;
        [Tooltip("How long and bright a vein's shafts are, times the usual: x on an untouched vein, y on one about to open.")]
        [SerializeField] private Vector2 _light = new(1f, 3.4f);
        [Tooltip("How fast the light follows the drilling, its strength a second.")]
        [SerializeField, Min(0.1f)] private float _lightSpeed = 4f;

        [Header("Opening")]
        [SerializeField] private VfxDefinition _openFlash;
        [SerializeField] private VfxDefinition _openSparks;
        [Tooltip("The size of the opening's effects: a rock's own break effect on a rock this share of the size.")]
        [SerializeField, Range(0.05f, 1f)] private float _openEffectShare = 0.45f;
        [SerializeField] private FMODUnity.EventReference _openSound;
        [Tooltip("How loud an opening is, a share of the event's own volume: quieter than a whole rock breaking.")]
        [SerializeField, Range(0f, 1f)] private float _openSoundVolume = 0.4f;

        public float DamageMultiplier => _damageMultiplier;
        public float HitReachShare => _hitReachShare;
        public float LightReachShare => _lightReachShare;
        public Vector2 Light => _light;
        public float LightSpeed => _lightSpeed;
        public VfxDefinition OpenFlash => _openFlash;
        public VfxDefinition OpenSparks => _openSparks;
        public float OpenEffectShare => _openEffectShare;
        public FMODUnity.EventReference OpenSound => _openSound;
        public float OpenSoundVolume => _openSoundVolume;
    }
}
