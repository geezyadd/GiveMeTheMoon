using UnityEngine;

namespace Features.GrappleModule {
    [CreateAssetMenu(
        fileName = nameof(GrappleConfiguration) + "_Default",
        menuName = "Configurations/GrappleModule/" + nameof(GrappleConfiguration))]
    public sealed class GrappleConfiguration : ScriptableObject {
        [Tooltip("What the aim ray can hook. Leave out the ragdoll layer: a player's own limbs are not under its " +
            "player object, so only the mask keeps the ray off them.")]
        [SerializeField] private LayerMask _aimMask = Physics.DefaultRaycastLayers;
        [Tooltip("The release button lets go of the rope whose hook is nearest the crosshair, at most this many " +
            "degrees off it.")]
        [SerializeField, Range(0f, 90f)] private float _releaseAimAngle = 15f;
        [Tooltip("The colour of the rope the release button would let go of, on its owner's screen.")]
        [SerializeField] private Color _aimedLineColor = new(1f, 0.35f, 0.25f, 1f);
        [Tooltip("The rope starts this high over the body's centre, metres.")]
        [SerializeField] private float _originHeight = 0.3f;
        [Tooltip("The rope never gets shorter than this when it hooks, metres.")]
        [SerializeField, Min(0f)] private float _minLength = 1.5f;
        [Tooltip("A rope hooked farther than this reels in to it, metres; one hooked closer keeps its length.")]
        [SerializeField, Min(0f)] private float _reeledLength = 3f;
        [Tooltip("How fast a far hook's rope reels in to its reeled length, metres a second. The stretched rope then " +
            "pulls both ends by their masses: the player toward a heavy rock, a light rock toward the player.")]
        [SerializeField, Min(0f)] private float _reelSpeed = 10f;
        [Tooltip("Pull per metre the rope is stretched past its length, m/s² on the pair's reduced mass.")]
        [SerializeField, Min(0f)] private float _stiffness = 40f;
        [Tooltip("Pull per m/s the rope stretches at, m/s² on the pair's reduced mass.")]
        [SerializeField, Min(0f)] private float _damping = 8f;
        [Tooltip("The pull never gets stronger than this, m/s² on the pair's reduced mass.")]
        [SerializeField, Min(0f)] private float _maxAcceleration = 60f;

        public LayerMask AimMask =>
            _aimMask;

        public float ReleaseAimAngle =>
            _releaseAimAngle;

        public Color AimedLineColor =>
            _aimedLineColor;

        public float OriginHeight =>
            _originHeight;

        public float MinLength =>
            _minLength;

        public float ReeledLength =>
            _reeledLength;

        public float ReelSpeed =>
            _reelSpeed;

        public float Stiffness =>
            _stiffness;

        public float Damping =>
            _damping;

        public float MaxAcceleration =>
            _maxAcceleration;
    }
}
