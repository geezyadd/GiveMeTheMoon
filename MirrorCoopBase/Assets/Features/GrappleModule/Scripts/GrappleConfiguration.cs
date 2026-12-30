using Features.UpgradeModule;
using UnityEngine;

namespace Features.GrappleModule {
    [CreateAssetMenu(
        fileName = nameof(GrappleConfiguration) + "_Default",
        menuName = "Configurations/GrappleModule/" + nameof(GrappleConfiguration))]
    public sealed class GrappleConfiguration : ScriptableObject {
        [Tooltip("The upgrade whose value is how far from the player the rope can hook, metres.")]
        [SerializeField] private UpgradeDefinition _reachUpgrade;
        [Tooltip("The server takes a hook this much farther than the reach, metres: the body it sees lags behind.")]
        [SerializeField, Min(0f)] private float _reachServerSlack = 10f;
        [Tooltip("What the aim ray can hook. Leave out the ragdoll layer: a player's own limbs are not under its " +
            "player object, so only the mask keeps the ray off them.")]
        [SerializeField] private LayerMask _aimMask = Physics.DefaultRaycastLayers;
        [Tooltip("The hook also catches something just off the aim line, this far from it, metres, when it is nearer " +
            "than what the line hits (small rocks are easier to hook). 0 turns it off.")]
        [SerializeField, Min(0f)] private float _aimAssistRadius = 0.8f;
        [Tooltip("The aim assist takes a hit at most this many degrees off the crosshair (the one closest to it).")]
        [SerializeField, Range(0f, 30f)] private float _aimAssistMaxDegrees = 5f;
        [Tooltip("The layer of the players' ragdoll limbs: the rope is aimed at another player's visible body there " +
            "(GrappleCrewmateAim), with the same assist.")]
        [SerializeField] private LayerMask _crewmateAimMask;
        [Tooltip("A limb belongs to the player whose visible body is nearest to it, at most this far, metres.")]
        [SerializeField, Min(0.5f)] private float _crewmateLimbReach = 2f;
        [Header("Hooked to a rock from a floor: the hop off it")]
        [Tooltip("A rock hooked farther than this, metres, makes a player standing on a floor hop off it; nearer than this, the flight is over.")]
        [SerializeField, Min(0f)] private float _launchMinDistance = 5f;
        [Tooltip("How high the hop lifts the body over the floor, metres.")]
        [SerializeField, Min(0f)] private float _launchHopHeight = 2.4f;
        [Tooltip("How hard the hop is braked to its top, m/s2: more is a sharper, shorter hop of the same height.")]
        [SerializeField, Min(0.1f)] private float _launchHopBraking = 16f;
        [Tooltip("The rope starts to reel in this long before the top of the hop, seconds: it takes a moment to stretch, so the pull is felt at the top.")]
        [SerializeField, Min(0f)] private float _launchPullLeadSeconds = 0.15f;
        [Tooltip("The same hop off a rock the player stands on, to another rock: how high it lifts the body, metres. 0: none, the rope pulls at once.")]
        [SerializeField, Min(0f)] private float _rockHopOffHeight = 2.4f;
        [Header("Hooked to a platform, or pushing against it, from under its floor: the vault over its edge")]
        [Tooltip("Only a player outside the platform with the hips at most this high over its floor, metres; higher, the rope pulls straight.")]
        [SerializeField, Min(0f)] private float _vaultMaxStartHeight = 4f;
        [Tooltip("With no rope: the move keys held toward the platform this near to it start the vault too, metres.")]
        [SerializeField, Min(0f)] private float _vaultPushDistance = 1.5f;
        [Tooltip("The fastest vault started by the move keys, metres per second.")]
        [SerializeField, Min(1f)] private float _vaultPushSpeed = 16f;
        [Tooltip("How far outside the edge the player flies up past it, metres.")]
        [SerializeField, Min(0f)] private float _vaultEdgeClearance = 2.2f;
        [Tooltip("How much higher than standing on the floor the crest over the edge is, metres; the rounded turns cut about two thirds of it.")]
        [SerializeField, Min(0f)] private float _vaultCrestHeight = 3f;
        [Tooltip("How far in from the edge the way comes down to the floor, metres.")]
        [SerializeField, Min(0.5f)] private float _vaultLandingInset = 3f;
        [Tooltip("The speed over the crest, metres per second; from the landing's Flip Min Speed up the player lands in a somersault.")]
        [SerializeField, Min(1f)] private float _vaultCrestSpeed = 13f;
        [Tooltip("How hard the flight slows down to it on the way up, metres per second squared.")]
        [SerializeField, Min(0f)] private float _vaultBraking = 35f;
        [Tooltip("How sharply it may turn, metres per second squared: it slows down before a turn it could not make. Keep it under Max Acceleration.")]
        [SerializeField, Min(1f)] private float _vaultTurnAcceleration = 120f;
        [Tooltip("The jump over the edge aims to touch the floor at about this speed along it, metres per second.")]
        [SerializeField, Min(1f)] private float _vaultLandingSpeed = 9f;
        [Tooltip("How round the turns of the way are, metres.")]
        [SerializeField, Min(0f)] private float _vaultCornerRadius = 3f;
        [Tooltip("How far ahead on the way the player flies to, metres: more cuts the turns.")]
        [SerializeField, Min(0.1f)] private float _vaultLookAhead = 2.5f;
        [Header("A shot that hooks nothing (too far, or into the empty)")]
        [Tooltip("The rope flies out this far at most where its reach has no limit (the lobby, the first flight), metres.")]
        [SerializeField, Min(1f)] private float _missMaxLength = 130f;
        [Tooltip("It flies out to its whole length over this long, seconds...")]
        [SerializeField, Min(0.01f)] private float _missFlySeconds = 0.18f;
        [Tooltip("...hangs there this long...")]
        [SerializeField, Min(0f)] private float _missHangSeconds = 0.12f;
        [Tooltip("...and is sucked back over this long. No new shot until it is back.")]
        [SerializeField, Min(0.01f)] private float _missBackSeconds = 0.25f;
        [Tooltip("How deep the rope sags as it hangs, as a share of its length, and at most, metres.")]
        [SerializeField, Min(0f)] private float _missSagShare = 0.12f;
        [SerializeField, Min(0f)] private float _missMaxSag = 6f;
        [Tooltip("How far the rope whips sideways on its way back, metres.")]
        [SerializeField, Min(0f)] private float _missBackWave = 1.2f;
        [Header("Rope look (drawn on each peer on its own)")]
        [Tooltip("How many points the drawn rope bends through.")]
        [SerializeField, Range(2, 64)] private int _linePoints = 16;
        [Tooltip("How deep a slack rope sags, as a share of a hanging rope's sag for its slack.")]
        [SerializeField, Min(0f)] private float _lineSagShare = 1f;
        [Tooltip("A slack rope never sags deeper than this, metres.")]
        [SerializeField, Min(0f)] private float _lineMaxSag = 3f;
        [Tooltip("How far a sagging rope sways around its line, degrees, and how fast, swings a second.")]
        [SerializeField, Min(0f)] private float _lineSwayDegrees = 15f;
        [SerializeField, Min(0f)] private float _lineSwaySpeed = 0.6f;
        [Tooltip("A thrown rope hangs loose: right after the shot it sags by this share of the gap to the hook...")]
        [SerializeField, Min(0f)] private float _lineThrowSagShare = 0.15f;
        [Tooltip("...at most this deep, metres...")]
        [SerializeField, Min(0f)] private float _lineThrowMaxSag = 4f;
        [Tooltip("...and pulls taut over this long after it hooked, seconds. A rope with the feet planted is always taut.")]
        [SerializeField, Min(0.01f)] private float _lineThrowSettleSeconds = 0.5f;
        [Tooltip("How long the rope takes to fly out to where it hooked, seconds.")]
        [SerializeField, Min(0.01f)] private float _lineFlySeconds = 0.12f;
        [Tooltip("How far the rope shakes sideways once the hook bites, metres.")]
        [SerializeField, Min(0f)] private float _lineHookWave = 0.25f;
        [Tooltip("How far a slack rope shakes sideways as it snaps taut, metres per metre of the sag it had (capped below).")]
        [SerializeField, Min(0f)] private float _lineSnapWavePerSag = 0.5f;
        [SerializeField, Min(0f)] private float _lineMaxSnapWave = 0.5f;
        [Tooltip("A rope counts as snapping taut only if it had at least this much sag, metres.")]
        [SerializeField, Min(0f)] private float _lineSnapMinSag = 0.2f;
        [Tooltip("How long a shake of the rope dies down over, seconds; how many swings a second; how many bends along it.")]
        [SerializeField, Min(0.01f)] private float _lineWaveSeconds = 0.3f;
        [SerializeField, Min(0f)] private float _lineWaveFrequency = 9f;
        [SerializeField, Range(1, 8)] private int _lineWaveBends = 3;
        [Tooltip("The view's kick of the rope's owner as the rope snaps taut, degrees, over seconds; 0 is off.")]
        [SerializeField, Min(0f)] private float _lineSnapKickDegrees = 0.8f;
        [SerializeField, Min(0.01f)] private float _lineSnapKickSeconds = 0.2f;
        [Tooltip("The rope starts this high over the body's centre, metres.")]
        [SerializeField] private float _originHeight = 0.3f;
        [Tooltip("The rope never gets shorter than this when it hooks, metres.")]
        [SerializeField, Min(0f)] private float _minLength = 1.5f;
        [Tooltip("A rope hooked farther than this reels in to it, metres; one hooked closer keeps its length.")]
        [SerializeField, Min(0f)] private float _reeledLength = 3f;
        [Tooltip("How fast a far hook's rope reels in to its reeled length, metres a second. The stretched rope then " +
            "pulls both ends by their masses: the player toward a heavy rock, a light rock toward the player.")]
        [SerializeField, Min(0f)] private float _reelSpeed = 10f;
        [Tooltip("A longer rope reels in faster than that, so a hook at its whole length reels in within this time, seconds.")]
        [SerializeField, Min(0.1f)] private float _longestReelSeconds = 1.8f;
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
        [SerializeField, Min(0f)] private float _targetMaxTurnDegreesPerSecond = 2f;
        [Header("Flying to the hooked rock and standing on it")]
        [Tooltip("The grapple button held this long after the hook flies the player to the rock and stands it there, " +
            "seconds; let go sooner, the rope only pulls.")]
        [SerializeField, Min(0f)] private float _plantHoldSeconds = 0.2f;
        [Tooltip("The jump key on a rock lets go of it and pushes the body off along the surface's normal at this speed, " +
            "metres per second.")]
        [SerializeField, Min(0f)] private float _jumpOffSpeed = 6f;
        [Tooltip("Letting go of the button this many seconds before the feet reach the rock (at the body's speed) still " +
            "lands and stands there, as if the button were held to the end.")]
        [SerializeField, Min(0f)] private float _landingKeepSeconds = 0.3f;
        [Tooltip("Letting go of the button this close to the standing spot still lands there, however slow, metres.")]
        [SerializeField, Min(0f)] private float _landingKeepDistance = 2f;
        [Tooltip("The body's centre is held this far out from the planted point along the surface's normal, metres.")]
        [SerializeField, Min(0f)] private float _plantStandHeight = 0.8f;
        [Tooltip("The body stops colliding with the rock it stands on only once it is this close to its standing spot, " +
            "metres: a plant made from afar keeps the rock solid on the way, so the body hits it instead of passing through.")]
        [SerializeField, Min(0f)] private float _plantCollisionOffDistance = 0.6f;
        [Tooltip("...and only once it moves slower than this against the rock, m/s: a body flying in hits the rock first.")]
        [SerializeField, Min(0f)] private float _plantCollisionOffSpeed = 1.5f;
        [Tooltip("Pull toward the standing spot per metre off it, m/s².")]
        [SerializeField, Min(0f)] private float _plantStiffness = 80f;
        [Tooltip("Pull per m/s of speed off the planted point's own speed, m/s².")]
        [SerializeField, Min(0f)] private float _plantDamping = 14f;
        [Tooltip("The hold never pulls harder than this, m/s².")]
        [SerializeField, Min(0f)] private float _plantMaxAcceleration = 150f;
        [Tooltip("How hard a body flying in to its standing spot (a drill plant made from afar) is braked, m/s²: it " +
            "comes in no faster than it could stop from at this braking; smaller brakes earlier and softer.")]
        [SerializeField, Min(0f)] private float _plantApproachBraking = 20f;
        [Tooltip("The speed a body flying in still has as it reaches its standing spot, metres a second.")]
        [SerializeField, Min(0f)] private float _plantApproachEndSpeed = 1f;
        [Tooltip("The approach brake never slows the body harder than this, m/s².")]
        [SerializeField, Min(0f)] private float _plantMaxBrake = 400f;
        [Tooltip("How long the body and the view take to turn feet to the rock and back upright, seconds.")]
        [SerializeField, Min(0.01f)] private float _plantTurnSeconds = 0.25f;
        [Tooltip("The somersault onto the rock starts this long before it, seconds. 0: none, the feet only flip to the rock.")]
        [SerializeField, Min(0f)] private float _rockFlipSeconds = 0.9f;
        [Tooltip("A flight that has less than this left has no somersault, seconds.")]
        [SerializeField, Min(0f)] private float _rockFlipMinSeconds = 0.5f;
        [Tooltip("A flight to a rock too short for a somersault is a hop, a plain jump; shorter than this, seconds, it is only a step.")]
        [SerializeField, Min(0f)] private float _rockHopMinSeconds = 0.15f;
        [Tooltip("How long a hop to a near rock takes, seconds, however far the rock is: more is slower. A body already flying faster keeps its speed.")]
        [SerializeField, Min(0.05f)] private float _rockHopSeconds = 0.5f;
        [Tooltip("How far the hips go down as the knees give in on landing on a rock, metres. 0: none.")]
        [SerializeField, Range(0f, 0.8f)] private float _rockLandDip = 0.5f;
        [Tooltip("How long going down and up again takes, seconds.")]
        [SerializeField, Min(0.05f)] private float _rockLandDipSeconds = 0.55f;
        [Tooltip("How fast the body turns its feet to the rock in a hop: the time constant, seconds.")]
        [SerializeField, Min(0.01f)] private float _rockHopTurnSeconds = 0.08f;
        [Tooltip("The landing of a hop starts this long before the feet touch, seconds.")]
        [SerializeField, Min(0f)] private float _rockHopSettleSeconds = 0.06f;
        [Tooltip("The flight pose ends this long before the feet begin to turn to the rock, seconds.")]
        [SerializeField, Min(0f)] private float _poseEndBeforeFeetSeconds = 0.1f;
        [Tooltip("A flight to a rock shows either a flight pose or a somersault: the share of those with a pose picked that keep it, 0 to 1; all the others end with a somersault.")]
        [SerializeField, Range(0f, 1f)] private float _poseInsteadOfRockFlipChance = 0.5f;
        [Tooltip("How long the landing on the feet after it lasts, seconds; a step ends it.")]
        [SerializeField, Min(0f)] private float _rockLandSeconds = 0.5f;
        [Tooltip("A body flying to its standing spot flies head first until this long before the rock, seconds, then flips its feet to it.")]
        [SerializeField, Min(0f)] private float _plantLandingTurnSeconds = 0.3f;
        [Tooltip("How fast the body goes head first on the way and makes that flip: the time constant, seconds.")]
        [SerializeField, Min(0f)] private float _plantPoseTurnSeconds = 0.1f;
        [Tooltip("Whether the view turns with the body standing on a rock's side. Off: the view stays level, only the " +
            "body turns.")]
        [SerializeField] private bool _plantTurnsView;
        [Tooltip("How long the view takes to turn with the body, eased in and out, seconds (about the time to get most " +
            "of the way). Slower than the body, so the turn does not sicken.")]
        [SerializeField, Min(0.01f)] private float _plantViewTurnSeconds = 0.6f;
        [Header("Walking on the hooked rock")]
        [Tooltip("The rope is hooked anew at the feet once its hook is this far from them, metres.")]
        [SerializeField, Min(0.1f)] private float _walkRopeStep = 1.5f;
        [Tooltip("From the first step on a rock the view turns with the player (Plant View Turn Seconds), so the rock stays " +
            "under the feet on screen; off, the view stays level (the turning view made the player dizzy).")]
        [SerializeField] private bool _walkTurnsView;
        [Tooltip("How fast a held walk key comes back to where it leads on the screen, the time constant, seconds.")]
        [SerializeField, Min(0.01f)] private float _walkScreenFollowSeconds = 0.15f;
        [Tooltip("How often the owner tells the server where it walked, seconds.")]
        [SerializeField, Min(0.02f)] private float _walkSendSeconds = 0.1f;
        [Header("Landing that breaks the rock (a weapon with a landing break speed)")]
        [Tooltip("This close to its standing spot the body has landed, metres.")]
        [SerializeField, Min(0f)] private float _landingTouchDistance = 1f;
        [Tooltip("This close to its standing spot a body the rock has stopped has landed too, metres.")]
        [SerializeField, Min(0f)] private float _landingNearDistance = 3f;
        [Tooltip("The server takes a landing only with the body this close to the planted point, metres (the body it " +
            "sees lags behind the player's own).")]
        [SerializeField, Min(0f)] private float _landingServerDistance = 8f;

        public float LaunchMinDistance => _launchMinDistance;
        public float LaunchHopHeight => _launchHopHeight;
        public float LaunchHopBraking => _launchHopBraking;
        // From the hook to the rope's pull, for a player who hops off a floor or a rock first.
        public float PullDelaySeconds(GrappleHopKind hop) => hop switch {
            GrappleHopKind.Floor => PullDelayFor(_launchHopHeight),
            GrappleHopKind.Rock => PullDelayFor(_rockHopOffHeight),
            _ => 0f
        };
        public float RockHopOffHeight => _rockHopOffHeight;
        public LayerMask AimMask =>
            _aimMask;

        public float AimAssistRadius =>
            _aimAssistRadius;

        public float AimAssistMaxDegrees =>
            _aimAssistMaxDegrees;

        public LayerMask CrewmateAimMask => _crewmateAimMask;
        public float CrewmateLimbReach => _crewmateLimbReach;

        public float MissMaxLength => _missMaxLength;
        public float MissFlySeconds => _missFlySeconds;
        public float MissHangSeconds => _missHangSeconds;
        public float MissBackSeconds => _missBackSeconds;
        public float MissSagShare => _missSagShare;
        public float MissMaxSag => _missMaxSag;
        public float MissBackWave => _missBackWave;
        public int LinePoints => _linePoints;
        public float LineSagShare => _lineSagShare;
        public float LineMaxSag => _lineMaxSag;
        public float LineSwayDegrees => _lineSwayDegrees;
        public float LineSwaySpeed => _lineSwaySpeed;
        public float LineFlySeconds => _lineFlySeconds;
        public float LineThrowSagShare => _lineThrowSagShare;
        public float LineThrowMaxSag => _lineThrowMaxSag;
        public float LineThrowSettleSeconds => _lineThrowSettleSeconds;
        public float LineHookWave => _lineHookWave;
        public float LineSnapWavePerSag => _lineSnapWavePerSag;
        public float LineMaxSnapWave => _lineMaxSnapWave;
        public float LineSnapMinSag => _lineSnapMinSag;
        public float LineWaveSeconds => _lineWaveSeconds;
        public float LineWaveFrequency => _lineWaveFrequency;
        public int LineWaveBends => _lineWaveBends;
        public float LineSnapKickDegrees => _lineSnapKickDegrees;
        public float LineSnapKickSeconds => _lineSnapKickSeconds;

        public float OriginHeight =>
            _originHeight;

        public float MinLength =>
            _minLength;

        public float ReeledLength =>
            _reeledLength;

        public float ReelSpeed =>
            _reelSpeed;

        public float LongestReelSeconds =>
            _longestReelSeconds;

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


        public float PlantHoldSeconds =>
            _plantHoldSeconds;

        public float JumpOffSpeed => _jumpOffSpeed;

        public float LandingKeepSeconds => _landingKeepSeconds;

        public float LandingKeepDistance => _landingKeepDistance;

        public float PlantStandHeight =>
            _plantStandHeight;

        public float PlantCollisionOffDistance =>
            _plantCollisionOffDistance;

        public float PlantCollisionOffSpeed =>
            _plantCollisionOffSpeed;

        public float PlantStiffness =>
            _plantStiffness;

        public float PlantDamping =>
            _plantDamping;

        public float PlantMaxAcceleration =>
            _plantMaxAcceleration;

        public float PlantApproachBraking =>
            _plantApproachBraking;

        public float PlantApproachEndSpeed =>
            _plantApproachEndSpeed;

        public float PlantMaxBrake =>
            _plantMaxBrake;

        public float RockFlipSeconds => _rockFlipSeconds;
        public float RockHopMinSeconds => _rockHopMinSeconds;
        public float RockHopSeconds => _rockHopSeconds;
        public float RockLandDip => _rockLandDip;
        public float RockLandDipSeconds => _rockLandDipSeconds;
        public float RockHopTurnSeconds => _rockHopTurnSeconds;
        public float RockHopSettleSeconds => _rockHopSettleSeconds;
        public float RockFlipMinSeconds => _rockFlipMinSeconds;
        public float PoseEndBeforeFeetSeconds => _poseEndBeforeFeetSeconds;
        public float PoseInsteadOfRockFlipChance => _poseInsteadOfRockFlipChance;
        public float RockLandSeconds => _rockLandSeconds;
        public float PlantLandingTurnSeconds => _plantLandingTurnSeconds;
        public float PlantPoseTurnSeconds => _plantPoseTurnSeconds;
        public float PlantTurnSeconds =>
            _plantTurnSeconds;

        public bool PlantTurnsView =>
            _plantTurnsView;

        public float PlantViewTurnSeconds =>
            _plantViewTurnSeconds;

        public float WalkRopeStep =>
            _walkRopeStep;

        public bool WalkTurnsView =>
            _walkTurnsView;

        public float WalkScreenFollowSeconds =>
            _walkScreenFollowSeconds;

        public float VaultMaxStartHeight =>
            _vaultMaxStartHeight;

        public float VaultPushDistance =>
            _vaultPushDistance;

        public float VaultPushSpeed =>
            _vaultPushSpeed;

        public float VaultLandingSpeed =>
            _vaultLandingSpeed;

        public float VaultTurnAcceleration =>
            _vaultTurnAcceleration;

        public float VaultEdgeClearance =>
            _vaultEdgeClearance;

        public float VaultCrestHeight =>
            _vaultCrestHeight;

        public float VaultLandingInset =>
            _vaultLandingInset;

        public float VaultCrestSpeed =>
            _vaultCrestSpeed;

        public float VaultBraking =>
            _vaultBraking;

        public float VaultCornerRadius =>
            _vaultCornerRadius;

        public float VaultLookAhead =>
            _vaultLookAhead;

        public float WalkSendSeconds =>
            _walkSendSeconds;

        public float LandingTouchDistance =>
            _landingTouchDistance;

        public float LandingNearDistance =>
            _landingNearDistance;

        public float LandingServerDistance =>
            _landingServerDistance;

        public UpgradeDefinition ReachUpgrade =>
            _reachUpgrade;

        public float ReachServerSlack =>
            _reachServerSlack;

        private float PullDelayFor(float height) =>
            Mathf.Max(GrappleHop.Seconds(height, _launchHopBraking) - _launchPullLeadSeconds, 0f);
    }
}
