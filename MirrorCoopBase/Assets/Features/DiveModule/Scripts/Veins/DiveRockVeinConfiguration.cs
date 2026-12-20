using Features.VfxModule;
using UnityEngine;

namespace Features.DiveModule.Veins {
    // How the veins of the big rocks break and look. How many a rock has is in its size class.
    [CreateAssetMenu(fileName = "DiveRockVeinConfiguration", menuName = "Dive/Rock Vein Configuration")]
    public sealed class DiveRockVeinConfiguration : ScriptableObject {
        [Header("Breaking")]
        [Tooltip("How many times faster a rock breaks by its veins than by its plain stone.")]
        [SerializeField, Min(1f)] private float _damageMultiplier = 4f;
        [Tooltip("A hit this near a vein strikes it, a share of the rock's size.")]
        [SerializeField, Range(0.01f, 0.5f)] private float _hitReachShare = 0.15f;

        [Header("Look")]
        [Tooltip("The vein's core: its radius, a share of the rock's size.")]
        [SerializeField, Min(0.01f)] private float _coreRadiusShare = 0.05f;
        [Tooltip("The width of the glow around a vein, a share of the rock's size.")]
        [SerializeField, Min(0.01f)] private float _haloShare = 0.5f;
        [Tooltip("How far the bright lines run from the core over the stone, a share of the rock's size.")]
        [SerializeField, Min(0.01f)] private float _armShare = 0.42f;
        [Tooltip("How many bunches of two or three lines run out of the core.")]
        [SerializeField, Range(1, 4)] private int _armBunches = 2;
        [SerializeField, Min(0.005f)] private float _armStepShare = 0.03f;
        [SerializeField, Min(0.001f)] private float _armWidthShare = 0.045f;
        [Tooltip("How far the lines are lifted off the stone, metres.")]
        [SerializeField, Min(0f)] private float _armLift = 0.04f;
        [Tooltip("The share of the lines drawn on an untouched vein; they grow to the whole as it is drilled.")]
        [SerializeField, Range(0.1f, 1f)] private float _leastArms = 0.6f;
        [SerializeField, ColorUsage(false, true)] private Color _coreColor = new(3f, 0.35f, 0.04f);
        [SerializeField, ColorUsage(false, true)] private Color _haloColor = new(1f, 0.2f, 0.03f);
        [Tooltip("An open vein: burnt out.")]
        [SerializeField, ColorUsage(false, true)] private Color _openColor = new(0.02f, 0.015f, 0.02f);

        [Header("Pulse")]
        [Tooltip("Beats a second: x on an untouched vein, y on one about to open.")]
        [SerializeField] private Vector2 _pulsesPerSecond = new(0.8f, 5f);
        [Tooltip("How much of the brightness a beat takes away.")]
        [SerializeField, Range(0f, 1f)] private float _pulseDepth = 0.45f;
        [Tooltip("How many times wider the core is just before it opens.")]
        [SerializeField, Min(1f)] private float _swollenScale = 1.6f;

        [Header("Opening")]
        [SerializeField] private VfxDefinition _openFlash;
        [SerializeField] private VfxDefinition _openSparks;
        [Tooltip("The size of the opening's effects: a rock's own break effect on a rock this share of the size.")]
        [SerializeField, Range(0.05f, 1f)] private float _openEffectShare = 0.45f;

        public float DamageMultiplier => _damageMultiplier;
        public float HitReachShare => _hitReachShare;
        public float CoreRadiusShare => _coreRadiusShare;
        public float HaloShare => _haloShare;
        public float ArmShare => _armShare;
        public int ArmBunches => _armBunches;
        public float ArmStepShare => _armStepShare;
        public float ArmWidthShare => _armWidthShare;
        public float ArmLift => _armLift;
        public float LeastArms => _leastArms;
        public Color CoreColor => _coreColor;
        public Color HaloColor => _haloColor;
        public Color OpenColor => _openColor;
        public Vector2 PulsesPerSecond => _pulsesPerSecond;
        public float PulseDepth => _pulseDepth;
        public float SwollenScale => _swollenScale;
        public VfxDefinition OpenFlash => _openFlash;
        public VfxDefinition OpenSparks => _openSparks;
        public float OpenEffectShare => _openEffectShare;
    }
}
