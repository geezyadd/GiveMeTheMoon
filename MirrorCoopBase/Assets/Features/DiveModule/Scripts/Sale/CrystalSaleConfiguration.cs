using Features.VfxModule;
using UnityEngine;

namespace Features.DiveModule.Sale {
    [CreateAssetMenu(
        fileName = nameof(CrystalSaleConfiguration) + "_Default",
        menuName = "Configurations/DiveModule/" + nameof(CrystalSaleConfiguration))]
    public sealed class CrystalSaleConfiguration : ScriptableObject {
        [Header("The sale (server)")]
        [Tooltip("A player this near to the shop, metres, sells the crystals they carry.")]
        [SerializeField, Min(0f)] private float _range = 8f;
        [Tooltip("Time between two crystals leaving a player, seconds.")]
        [SerializeField, Min(0.02f)] private float _gapSeconds = 0.1f;
        [Tooltip("A full pocket goes in at most this many crystals, each worth more, so a rich sale is not a long one.")]
        [SerializeField, Min(1)] private int _maxCrystals = 14;
        [Header("The flight into the shop")]
        [Tooltip("A crystal's length, metres: a random one in this range.")]
        [SerializeField] private Vector2 _crystalLength = new(0.45f, 0.75f);
        [Tooltip("How fast a crystal pops out of the player, m/s.")]
        [SerializeField, Min(0f)] private float _throwSpeed = 7f;
        [Tooltip("The pop dies down over about this long, seconds.")]
        [SerializeField, Min(0.01f)] private float _slowdownSeconds = 0.25f;
        [Tooltip("The shop starts to draw a crystal in this long after it popped out, seconds.")]
        [SerializeField, Min(0f)] private float _holdSeconds = 0.15f;
        [SerializeField, Min(0.01f)] private float _flySeconds = 0.55f;
        [Tooltip("A heavy crystal hangs this long before the shop draws it in, and flies this long, seconds.")]
        [SerializeField, Min(0f)] private float _heavyHoldSeconds = 0.4f;
        [SerializeField, Min(0.01f)] private float _heavyFlySeconds = 1f;
        [Header("A crystal going into the shop")]
        [Tooltip("Plays at the shop's window at every crystal.")]
        [SerializeField] private VfxDefinition _burst;
        [SerializeField, Min(0f)] private float _burstScale = 1f;
        [Tooltip("How much wider an average crystal makes the shop, as a share of its size; it gets lower by half as much.")]
        [SerializeField, Min(0f)] private float _pulseKick = 0.07f;
        [Tooltip("The shop never swells or shrinks more than this, as a share of its size.")]
        [SerializeField, Range(0f, 0.5f)] private float _pulseMost = 0.14f;
        [Tooltip("How many times a second the shop swells and shrinks back.")]
        [SerializeField, Min(0.1f)] private float _pulsesPerSecond = 5f;
        [Tooltip("How fast the pulse dies down: near 0 it wobbles for long, 1 it comes back without a wobble.")]
        [SerializeField, Range(0.05f, 1f)] private float _pulseDamping = 0.3f;
        [Tooltip("How strong the last crystal of a sale is; the others go from 0.8 to 1.3.")]
        [SerializeField, Min(0f)] private float _lastStrength = 2f;

        public float Range => _range;
        public float GapSeconds => _gapSeconds;
        public int MaxCrystals => _maxCrystals;
        public Vector2 CrystalLength => _crystalLength;
        public float ThrowSpeed => _throwSpeed;
        public float SlowdownSeconds => _slowdownSeconds;
        public float HoldSeconds => _holdSeconds;
        public float FlySeconds => _flySeconds;
        public float HeavyHoldSeconds => _heavyHoldSeconds;
        public float HeavyFlySeconds => _heavyFlySeconds;
        public VfxDefinition Burst => _burst;
        public float BurstScale => _burstScale;
        public float PulseKick => _pulseKick;
        public float PulseMost => _pulseMost;
        public float PulsesPerSecond => _pulsesPerSecond;
        public float PulseDamping => _pulseDamping;
        public float LastStrength => _lastStrength;
    }
}
