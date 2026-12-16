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
        [Tooltip("The share of the turn the rope's pull at the hook point gives a hooked rock: 1 spins it as physics " +
            "would, 0 never spins it.")]
        [SerializeField, Range(0f, 1f)] private float _targetTurnShare = 0.8f;
        [Tooltip("A hooked rock never turns faster than this, degrees a second, whatever spins it.")]
        [SerializeField, Min(0f)] private float _targetMaxTurnDegreesPerSecond = 10f;
        [Header("Standing on the hooked rock (the drill plants the feet)")]
        [Tooltip("The drill plants the feet only where it bites this close to the rope's origin, metres.")]
        [SerializeField, Min(0f)] private float _plantReach = 4f;
        [Tooltip("The body's centre is held this far out from the planted point along the surface's normal, metres.")]
        [SerializeField, Min(0f)] private float _plantStandHeight = 0.8f;
        [Tooltip("Pull toward the standing spot per metre off it, m/s².")]
        [SerializeField, Min(0f)] private float _plantStiffness = 80f;
        [Tooltip("Pull per m/s of speed off the planted point's own speed, m/s².")]
        [SerializeField, Min(0f)] private float _plantDamping = 14f;
        [Tooltip("The hold never pulls harder than this, m/s².")]
        [SerializeField, Min(0f)] private float _plantMaxAcceleration = 150f;
        [Tooltip("How long the body and the view take to turn feet to the rock and back upright, seconds.")]
        [SerializeField, Min(0.01f)] private float _plantTurnSeconds = 0.25f;
        [Tooltip("Whether the view turns with the body standing on a rock's side. Off: the view stays level, only the " +
            "body turns.")]
        [SerializeField] private bool _plantTurnsView;
        [Tooltip("Whether standing on a rock switches the view to a third-person orbit around the rock's middle, turned " +
            "only by the mouse (the rock's spin does not move it).")]
        [SerializeField] private bool _plantOrbitsView = true;
        [Tooltip("How far beyond the rock's surface under the player the orbit view stands, meters.")]
        [SerializeField, Min(0.5f)] private float _plantOrbitDistance = 6f;
        [Tooltip("How long the view blends into the orbit and back to the player's own view, seconds.")]
        [SerializeField, Min(0f)] private float _plantOrbitBlendSeconds = 0.8f;
        [Tooltip("How long the view takes to turn with the body, eased in and out, seconds (about the time to get most " +
            "of the way). Slower than the body, so the turn does not sicken.")]
        [SerializeField, Min(0.01f)] private float _plantViewTurnSeconds = 0.6f;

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

        public float TargetTurnShare =>
            _targetTurnShare;

        public float TargetMaxTurnDegreesPerSecond =>
            _targetMaxTurnDegreesPerSecond;

        public float PlantReach =>
            _plantReach;

        public float PlantStandHeight =>
            _plantStandHeight;

        public float PlantStiffness =>
            _plantStiffness;

        public float PlantDamping =>
            _plantDamping;

        public float PlantMaxAcceleration =>
            _plantMaxAcceleration;

        public float PlantTurnSeconds =>
            _plantTurnSeconds;

        public bool PlantTurnsView =>
            _plantTurnsView;

        public bool PlantOrbitsView =>
            _plantOrbitsView;

        public float PlantOrbitDistance =>
            _plantOrbitDistance;

        public float PlantOrbitBlendSeconds =>
            _plantOrbitBlendSeconds;

        public float PlantViewTurnSeconds =>
            _plantViewTurnSeconds;
    }
}
