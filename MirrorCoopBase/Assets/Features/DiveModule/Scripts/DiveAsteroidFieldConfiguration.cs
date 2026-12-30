using System;
using Features.DiveModule.Places;
using UnityEngine;

namespace Features.DiveModule {
    [CreateAssetMenu(
        fileName = nameof(DiveAsteroidFieldConfiguration) + "_Default",
        menuName = "Configurations/DiveModule/" + nameof(DiveAsteroidFieldConfiguration))]
    public sealed class DiveAsteroidFieldConfiguration : ScriptableObject {
        [Tooltip("The same seed lays the same field out.")]
        [SerializeField] private int _seed = 1;
        [Tooltip("The field is a ball around the platform, above and below it too: no asteroid's edge nearer to the platform's " +
            "centre than this, metres. At 20 no rock starts in the platform's gravity (8 m over its floor).")]
        [SerializeField, Min(0f)] private float _innerRadius = 20f;
        [Tooltip("No asteroid's centre farther than this from the platform's centre, metres: the size classes' distance " +
            "ranges stretch with it. Keep it under the overboard limits (ShipOverboardConfiguration, " +
            "900 m): past them a rock is removed and a player put back.")]
        [SerializeField, Min(0f)] private float _outerRadius = 180f;
        [Tooltip("On: no chains, every kind is scattered at random evenly through the space of its own range of distances. " +
            "Off: the spirals below and the strays between them.")]
        [SerializeField] private bool _isEvenFill;
        [Tooltip("The field as separate places of mixed rocks; on, it takes the place of the chains and of the even fill.")]
        [SerializeField] private DivePlacesSettings _places = new();
        [Header("Chains: spirals of rocks out of the platform to all sides (DiveAsteroidChains)")]
        [Tooltip("How many chains lead out of the platform, spread evenly to all sides, up and down too. The fewer, the " +
            "more rocks each one gets and the clearer its shape.")]
        [SerializeField, Min(1)] private int _chainCount = 4;
        [Tooltip("The steepest chain: the sine of its axis' angle up or down from level (0.75 is about 49 degrees).")]
        [SerializeField, Range(0f, 1f)] private float _chainMaxHeight = 0.75f;
        [Tooltip("How far off its place on the spiral a rock may lie, metres: x next to the platform, y at the far end.")]
        [SerializeField] private Vector2 _chainSpread = new(3f, 13f);
        [Tooltip("How wide a chain's spiral opens by its far end: degrees off its axis, seen from the platform. 0 makes " +
            "the chains straight lines.")]
        [SerializeField, Range(0f, 80f)] private float _chainSpiralAngle = 36f;
        [Tooltip("How soon the spiral opens: 1 evenly all the way (its first turns lie in one heap by the platform, where most rocks " +
            "are), less opens it wide right away.")]
        [SerializeField, Range(0.15f, 1f)] private float _chainSpiralOpening = 0.5f;
        [Tooltip("From a chain's rock to the next one, edge to edge: x metres plus y for every metre of the two rocks' middle width, so " +
            "bigger rocks stand farther apart. The spirals wind as many times as this needs.")]
        [SerializeField] private Vector2 _chainGap = new(5f, 0.6f);
        [Tooltip("This share of every chain kind's rocks leaves the chains and fills the emptiest places between them, " +
            "at its own kind's distance. 0: all stand in the chains.")]
        [SerializeField, Range(0f, 1f)] private float _chainStrayShare = 0.2f;
        [Tooltip("Two asteroids keep at least this gap between their sizes' spheres, metres.")]
        [SerializeField, Min(0f)] private float _minGap = 1f;
        [Tooltip("Health per metre of an asteroid's size: a 1 m rock has this much, a 6 m one six times as much.")]
        [SerializeField, Min(0.1f)] private float _healthPerMeter = 30f;
        [Tooltip("How dark a rock gets as it loses health: its colour is multiplied toward this at no health left.")]
        [SerializeField] private Color _brokenTint = new(0.3f, 0.3f, 0.3f, 1f);
        [Tooltip("The colour an unbreakable anchor rock has in place of its material's own.")]
        [SerializeField] private Color _unbreakableColor = new(0.32f, 0.33f, 0.37f, 1f);
        [Header("Cracks")]
        [Tooltip("A rock shows at most this many cracks (the crystal rocks' shader has room for 6); later hits away from them deepen the nearest one.")]
        [SerializeField, Min(1)] private int _maxCracks = 6;
        [Tooltip("A hit nearer than this to a crack's start deepens that crack, as a share of the rock's size.")]
        [SerializeField, Min(0f)] private float _crackMergeShare = 0.3f;
        [Tooltip("A crack is fully grown once this share of the rock's health went into it.")]
        [SerializeField, Min(0.01f)] private float _crackFullDamageShare = 0.35f;
        [Tooltip("How grown a crack shows from its first hit, 0 to 1.")]
        [SerializeField, Range(0f, 1f)] private float _crackLeastGrowth = 0.25f;
        [Tooltip("How long a fully grown crack's arm is, as a share of the rock's size.")]
        [SerializeField, Min(0f)] private float _crackArmShare = 0.45f;
        [Tooltip("How long one zigzag step of a crack is, as a share of the rock's size.")]
        [SerializeField, Min(0.005f)] private float _crackStepShare = 0.06f;
        [Tooltip("How wide a fully grown crack is at its start, metres per metre of the rock's size.")]
        [SerializeField, Min(0f)] private float _crackWidthPerMeter = 0.03f;
        [Tooltip("How far the crack lies over the surface, metres, so the rock does not hide it.")]
        [SerializeField, Min(0f)] private float _crackLift = 0.01f;
        [Header("Glow from inside (DiveAsteroidGlow)")]
        [Tooltip("The rock starts to glow once this share of its health is gone; it glows fully just before it breaks.")]
        [SerializeField, Range(0f, 1f)] private float _glowStartDamage = 0.15f;
        [Tooltip("The colour a crack turns as the rock glows (HDR: above 1 blooms).")]
        [SerializeField, ColorUsage(false, true)] private Color _crackGlowColor = new(4f, 1.6f, 0.4f, 1f);
        [Tooltip("How bright the light shafts out of the cracks get at full glow (times the shaft material's colour).")]
        [SerializeField, Min(0f)] private float _shaftIntensity = 1.5f;
        [Tooltip("How long a shaft of a fully grown crack is, as a share of the rock's size.")]
        [SerializeField, Min(0f)] private float _shaftLengthShare = 0.6f;
        [Tooltip("How wide a shaft is at the crack, as a share of the rock's size; it widens toward its tip.")]
        [SerializeField, Min(0f)] private float _shaftWidthShare = 0.06f;
        [Tooltip("How far apart the shafts stand along a crack, as a share of the rock's size.")]
        [SerializeField, Min(0.005f)] private float _shaftSpacingShare = 0.1f;
        [Tooltip("How far under the surface a shaft starts, as a share of the rock's size, so it seems to come from inside.")]
        [SerializeField, Min(0f)] private float _shaftSinkShare = 0.03f;
        [Tooltip("How long a new shaft takes to fly out of the rock to its full length, seconds (a longer one flies on " +
            "from where it was).")]
        [SerializeField, Min(0.01f)] private float _shaftFlySeconds = 0.35f;
        [Tooltip("The light inside a glowing rock: its colour.")]
        [SerializeField] private Color _innerLightColor = new(1f, 0.55f, 0.25f, 1f);
        [Tooltip("The inside light's intensity at full glow; 0 keeps it off.")]
        [SerializeField, Min(0f)] private float _innerLightIntensity = 6f;
        [Tooltip("The inside light's range, metres per metre of the rock's size.")]
        [SerializeField, Min(0f)] private float _innerLightRangePerMeter = 3f;
        [Tooltip("Past this share of its health gone, the glow flickers.")]
        [SerializeField, Range(0f, 1f)] private float _glowFlickerDamage = 0.75f;
        [Tooltip("How much the flicker dims the glow at most, 0 to 1.")]
        [SerializeField, Range(0f, 1f)] private float _glowFlickerAmount = 0.35f;
        [Tooltip("How fast the glow flickers.")]
        [SerializeField, Min(0f)] private float _glowFlickerSpeed = 14f;
        [Header("Crystal rocks' glow (DiveGeologyRockGlow; start, flicker and light numbers are the ones above)")]
        [Tooltip("How much brighter the light in a rock's cracks burns at full glow: y divided by x.")]
        [SerializeField] private Vector2 _veinEmission = new(2.3f, 4.8f);
        [Tooltip("The same for the crystals on a rock.")]
        [SerializeField] private Vector2 _crystalEmission = new(2.6f, 5.4f);
        [Tooltip("The colour of the light inside a glowing crystal rock.")]
        [SerializeField] private Color _crystalGlowLightColor = new(0.6f, 1f, 0.12f, 1f);
        [Tooltip("Up to this size, metres, a crystal rock's light shafts' length and inner light are in full; a bigger rock's are a smaller share of it.")]
        [SerializeField, Min(0.1f)] private float _glowReferenceSize = 3f;
        [Tooltip("How fast that share falls with the rock's size: 0 not at all, 1 the glow is the same metres on every " +
            "bigger rock, above 1 smaller in metres too.")]
        [SerializeField, Min(0f)] private float _glowSizeFalloff = 0.44f;
        [Header("Cracks open in jumps (DiveCrackSteps)")]
        [Tooltip("On: cracks stand still and then jump, like stone giving way; off: they open smoothly with the damage.")]
        [SerializeField] private bool _cracksJump;
        [Tooltip("In how many jumps a rock of Glow Reference Size cracks until it breaks; a bigger one has more, by Glow Size Falloff.")]
        [SerializeField, Min(1)] private int _rockCrackJumps = 6;
        [Tooltip("The same for a vein's cracks until it opens.")]
        [SerializeField, Min(1)] private int _veinCrackJumps = 5;
        [Tooltip("How uneven the jumps are: 0 a steady beat.")]
        [SerializeField, Range(0f, 1f)] private float _crackJumpUnevenness = 0.6f;
        [Tooltip("1: the jumps keep their pace; smaller: they come faster toward the break.")]
        [SerializeField, Range(0.3f, 1f)] private float _crackJumpRush = 0.75f;
        [Tooltip("How much brighter the light in the cracks and its shafts flash at a jump: 1 is twice as bright.")]
        [SerializeField, Min(0f)] private float _crackJumpFlash = 1f;
        [Tooltip("How long that flash takes to fade, seconds.")]
        [SerializeField, Min(0.01f)] private float _crackJumpFlashSeconds = 0.25f;
        [Tooltip("How fast the flight of a rock dies down once something fast knocked it away, whatever its kind has.")]
        [SerializeField, Min(0f)] private float _pushedDriftDamping = 1.2f;

        [Header("Break flash")]
        [Tooltip("The flash a rock bursts with (the explosion pack's flash and flares), played on every peer.")]
        [SerializeField] private Features.VfxModule.VfxDefinition _breakFlash;
        [Tooltip("The flash's scale per metre of the rock's size (scale 1 is the pack's small explosion).")]
        [SerializeField, Min(0f)] private float _breakFlashScalePerMeter = 0.3f;
        [Tooltip("The drill's green sparks and streaks flying a little past a rock that breaks, played once on every peer (authored for a 1 m rock).")]
        [SerializeField] private Features.VfxModule.VfxDefinition _breakSparks;
        [Tooltip("The sparks' scale per metre of the rock's size: at 1 they end just past the rock's surface.")]
        [SerializeField, Min(0f)] private float _breakSparksScalePerMeter = 1.6f;
        [Header("Shine sound")]
        [Tooltip("The looped sound of a rock that glows (past Glow Start Damage) until it breaks, at the rock on every peer.")]
        [SerializeField] private FMODUnity.EventReference _shineSound;
        [Tooltip("Rocks of this size, metres, and bigger shine at the sound's full volume just before the break; smaller ones stay quieter.")]
        [SerializeField, Min(0.1f)] private float _shineFullVolumeSize = 13.5f;
        [Tooltip("The loudest the tiniest rock shines, as a share of the full volume; the sizes between go evenly up to 1.")]
        [SerializeField, Range(0f, 1f)] private float _shineLeastVolume = 0.25f;
        [Header("Break sound")]
        [Tooltip("The sound of a rock that breaks, played once at its middle on every peer.")]
        [SerializeField] private FMODUnity.EventReference _breakSound;
        [Header("Break feel (the local player near a rock that bursts)")]
        [Tooltip("The screen shake of a rock bursting near the local player, at the burst's strength (distance and size).")]
        [SerializeField] private Features.CameraModule.Contracts.CameraShakeProfile _breakShake;
        [Tooltip("How far from a bursting rock's middle the player feels it, metres per metre of the rock's size.")]
        [SerializeField, Min(0f)] private float _breakReachPerMeter = 3f;
        [Tooltip("The rock size the numbers below are for, metres; a bigger rock hits harder, a smaller one softer.")]
        [SerializeField, Min(0.1f)] private float _breakReferenceSize = 2f;
        [Tooltip("How fast the burst pushes the player away right at the rock, m/s (less with distance).")]
        [SerializeField, Min(0f)] private float _breakRecoilSpeed = 4f;
        [Tooltip("How far the burst jolts the view away from it right at the rock, degrees.")]
        [SerializeField, Min(0f)] private float _breakKickDegrees = 2.5f;
        [Tooltip("How long the jolt takes to settle back, seconds.")]
        [SerializeField, Min(0.01f)] private float _breakKickSeconds = 0.35f;
        [Tooltip("The hit stop of the player whose drill broke the rock: the body's pose holds this long, seconds; 0 is off.")]
        [SerializeField, Min(0f)] private float _breakHitStopSeconds = 0.07f;
        [Header("Idle spin")]
        [Tooltip("A free rock (no rope on it) turns slowly around a random axis at a random speed in this range, degrees " +
            "a second. A rope on it stops this and the drift's spin damping calms it.")]
        [SerializeField] private Vector2 _idleSpinDegreesPerSecond = new(4f, 12f);
        [Tooltip("How fast a free rock's spin comes back to its idle spin, degrees a second per second (above the drift's " +
            "spin damping, which takes about 5 x the spin: 60 at 12 deg/s).")]
        [SerializeField, Min(0f)] private float _idleSpinRecovery = 80f;
        [Header("Rest (rocks far from every player stand still and cost nothing)")]
        [Tooltip("The body of a rock farther than this from every player sleeps in the physics, metres. The rock stays an " +
            "object that can be hooked and hit; whatever touches it wakes it.")]
        [SerializeField, Min(0f)] private float _sleepDistance = 60f;
        [Tooltip("A big rock is seen turning from farther off: it sleeps past its size times this, metres.")]
        [SerializeField, Min(0f)] private float _sleepDistancePerMeter = 4f;
        [Tooltip("An untouched rock farther than this from every player is data, not an object, metres. Keep it over what a player's things reach (a " +
            "thrown bomb 100).")]
        [SerializeField, Min(0f)] private float _restDistance = 120f;
        [Tooltip("A big rock is seen turning from farther off: it becomes data past its size times this, metres.")]
        [SerializeField, Min(0f)] private float _restDistancePerMeter = 15f;
        [Tooltip("A rock that still drifts faster than this does not rest, m/s.")]
        [SerializeField, Min(0f)] private float _restSpeed = 0.1f;
        [Tooltip("Every rock is looked at once in this time, seconds.")]
        [SerializeField, Min(0.02f)] private float _restCheckSeconds = 0.25f;
        [Header("Far rocks (untouched rocks past the rest distance are data, not objects)")]
        [Tooltip("At most this many rocks a frame become objects, and as many go back: making one takes about 0.7 ms.")]
        [SerializeField, Min(1)] private int _farRockChangesPerFrame = 4;
        [Tooltip("A peer that joins gets the list of far rocks in parts of this many a frame.")]
        [SerializeField, Range(1, 1000)] private int _farRocksSentPerFrame = 100;
        [Tooltip("The scene's fog covers at most this share of a crystal rock's colour, so a far one keeps its shape.")]
        [SerializeField, Range(0.01f, 1f)] private float _farRockMostFog = 0.8f;
        [Tooltip("A crystal rock dissolves before its last LOD ends, from this many times the height on the screen it ends at.")]
        [SerializeField, Range(1.01f, 3f)] private float _farRockVanishStart = 1.35f;
        [Tooltip("A far rock a player aims at becomes an object from this far, metres: over the longest rope.")]
        [SerializeField, Min(0f)] private float _aimWakeDistance = 320f;
        [Tooltip("The aim may miss the rock's edge by this much, degrees.")]
        [SerializeField, Range(0f, 20f)] private float _aimWakeDegrees = 3f;
        [Tooltip("How many far rocks along the aim, nearest first.")]
        [SerializeField, Min(1)] private int _aimWakeCount = 3;
        [Tooltip("How often a player's aim is looked along, seconds.")]
        [SerializeField, Min(0.02f)] private float _aimWakeSeconds = 0.1f;
        [Header("Falling apart (kinds with shards or crystals)")]
        [Tooltip("How fast the smaller rocks of a broken rock fly apart, m/s.")]
        [SerializeField, Min(0f)] private float _shardSpeed = 1.5f;
        [Tooltip("How far inside each other the smaller rocks start: 0, just clear of each other; 1, all in one place.")]
        [SerializeField, Range(0f, 1f)] private float _shardOverlap = 0.3f;
        [Tooltip("Smaller rocks that overlap are pushed apart at most this fast, m/s, so they never shoot away.")]
        [SerializeField, Min(0.1f)] private float _shardPushApartSpeed = 4f;
        [Tooltip("A smaller rock is never wider than this share of the rock it came out of.")]
        [SerializeField, Range(0.1f, 1f)] private float _maxShardShare = 0.7f;
        [Header("Many rocks breaking at once (Pooling)")]
        [Tooltip("The server breaks at most this many rocks in a frame, the rest in the next ones.")]
        [SerializeField, Min(1)] private int _mostBreaksPerFrame = 2;
        [Tooltip("Smaller rocks are made ahead for so many of the biggest rocks falling wholly apart at once.")]
        [SerializeField, Min(0)] private int _preparedRockFalls = 2;
        [Tooltip("A rock that is gone waits this long before it comes out as another one, seconds: whoever held it lets go meanwhile.")]
        [SerializeField, Min(0.5f)] private float _rockReuseSeconds = 1f;
        [Tooltip("So many flying crystals are made ahead.")]
        [SerializeField, Min(0)] private int _preparedCrystals = 400;
        [Tooltip("The crew upgrade whose value is how many crystals a player's pocket holds.")]
        [SerializeField] private Features.UpgradeModule.UpgradeDefinition _pocketUpgrade;
        [Header("Crystals out of a broken rock: thrown out, then into the player nearest to the rock (DiveCrystalBurst)")]
        [Tooltip("How fast the break throws the crystals out, m/s; the rock's size adds the number below.")]
        [SerializeField, Min(0f)] private float _crystalSpeed = 6f;
        [Tooltip("This much faster per metre of the rock's size, m/s.")]
        [SerializeField, Min(0f)] private float _crystalSpeedPerMeter = 0.8f;
        [Tooltip("The throw dies down over about this long, seconds.")]
        [SerializeField, Min(0.01f)] private float _crystalSlowdownSeconds = 0.35f;
        [Tooltip("How long after the break the player starts to draw the first crystal in, seconds.")]
        [SerializeField, Min(0f)] private float _crystalHoldSeconds = 0.7f;
        [Tooltip("Every next crystal of the rock comes this much later, seconds: they hit the player one by one.")]
        [SerializeField, Min(0f)] private float _crystalGapSeconds = 0.13f;
        [Tooltip("How long a crystal then flies into a player right at the rock, seconds.")]
        [SerializeField, Min(0.01f)] private float _crystalFlySeconds = 0.7f;
        [Tooltip("This much longer per metre between the player and the rock, seconds.")]
        [SerializeField, Min(0f)] private float _crystalFlySecondsPerMeter = 0.015f;
        [Tooltip("A crystal never flies longer than this, seconds, however far the player is.")]
        [SerializeField, Min(0.01f)] private float _crystalMaxFlySeconds = 2f;
        [Tooltip("How fast a crystal turns as it flies, at most, degrees a second.")]
        [SerializeField, Min(0f)] private float _crystalSpinDegreesPerSecond = 360f;
        [Tooltip("The break makes a crystal bounce like a spring: how much longer it stretches at first, a share of its " +
            "length (it gets thinner as much). 0: no bounce.")]
        [SerializeField, Range(0f, 0.9f)] private float _crystalBounceStretch = 0.6f;
        [Tooltip("How many times a second a crystal stretches and squashes; its glow pulses with it.")]
        [SerializeField, Min(0f)] private float _crystalBouncesPerSecond = 3f;
        [Tooltip("The bounce dies down over about this long, seconds (the glow's pulse three times as long).")]
        [SerializeField, Min(0.01f)] private float _crystalBounceSettleSeconds = 0.4f;
        [Tooltip("How many times its own emission a crystal burns at on a beat and as it reaches the player.")]
        [SerializeField, Min(1f)] private float _crystalGlowPeak = 6f;
        [Header("The debug window's \"A lot of rocks\" (DiveExtraRocks)")]
        [SerializeField, Min(1)] private int _extraRocks = 10000;
        [Header("A crystal going into a player (DiveCrystalCollect)")]
        [Tooltip("Whether the player's whole body flashes at every crystal; the two numbers below are that flash.")]
        [SerializeField] private bool _isCollectFlashOn;
        [Tooltip("The glow a crystal gives the player's whole body for a moment: the colour the crystal shines with.")]
        [SerializeField, ColorUsage(false, true)] private Color _collectFlashColor = new(0.6f, 1.1f, 0.05f);
        [Tooltip("The glow dies down over this long, seconds.")]
        [SerializeField, Min(0.01f)] private float _collectFlashSeconds = 0.2f;
        [Tooltip("How far the player's own view jolts at every crystal, degrees.")]
        [SerializeField, Min(0f)] private float _collectKickDegrees = 1.2f;
        [SerializeField, Min(0.01f)] private float _collectKickSeconds = 0.18f;
        [Tooltip("The sound of a crystal going into the local player, heard by that player only (no position).")]
        [SerializeField] private FMODUnity.EventReference _collectSound;
        [Tooltip("Crystals that come closer together than this share one collect sound, seconds.")]
        [SerializeField, Min(0f)] private float _collectSoundGapSeconds = 0.04f;
        [Tooltip("Every crystal soon after the last one sounds this much higher, semitones; 0 is always the same pitch.")]
        [SerializeField, Min(0f)] private float _collectPitchStepSemitones = 1f;
        [Tooltip("The collect sound never climbs higher than this above its own pitch, semitones (12 is an octave).")]
        [SerializeField, Min(0f)] private float _collectPitchMaxSemitones = 12f;
        [Tooltip("After this long without a crystal the pitch starts over, seconds.")]
        [SerializeField, Min(0f)] private float _collectPitchResetSeconds = 2f;
        [Header("The laser's ricochet (DiveLaserRicochet)")]
        [Tooltip("How far from a rock the beam finds the next one to hop on to, metres.")]
        [SerializeField, Min(1f)] private float _ricochetReach = 30f;
        [Tooltip("The share of the beam's damage since the last hop each rock it hops on to takes.")]
        [SerializeField, Min(0f)] private float _ricochetDamageShare = 0.7f;
        [Tooltip("How often a player's beam hops, seconds: the damage between hops adds up.")]
        [SerializeField, Min(0.05f)] private float _ricochetSecondsBetween = 0.3f;

        [Header("Size classes")]
        [SerializeField] private DiveAsteroidSizeClass[] _sizeClasses = Array.Empty<DiveAsteroidSizeClass>();

        public int Seed => _seed;
        public float InnerRadius => _innerRadius;
        public int ChainCount => _chainCount;
        public float ChainMaxHeight => _chainMaxHeight;
        public Vector2 ChainSpread => _chainSpread;
        public float ChainSpiralAngle => _chainSpiralAngle;
        public float ChainSpiralOpening => _chainSpiralOpening;
        public Vector2 ChainGap => _chainGap;
        public float ChainStrayShare => _chainStrayShare;
        public float OuterRadius => _outerRadius;
        public bool IsEvenFill => _isEvenFill;
        public DivePlacesSettings Places => _places;
        public float MinGap => _minGap;
        public float HealthPerMeter => _healthPerMeter;
        public Color BrokenTint => _brokenTint;
        public Color UnbreakableColor => _unbreakableColor;
        public int MaxCracks => _maxCracks;
        public bool CracksJump => _cracksJump;
        public int RockCrackJumps => _rockCrackJumps;
        public int VeinCrackJumps => _veinCrackJumps;
        public float CrackJumpUnevenness => _crackJumpUnevenness;
        public float CrackJumpRush => _crackJumpRush;
        public float CrackJumpFlash => _crackJumpFlash;
        public float CrackJumpFlashSeconds => _crackJumpFlashSeconds;
        public float CrackMergeShare => _crackMergeShare;
        public float CrackFullDamageShare => _crackFullDamageShare;
        public float CrackLeastGrowth => _crackLeastGrowth;
        public float CrackArmShare => _crackArmShare;
        public float CrackStepShare => _crackStepShare;
        public float CrackWidthPerMeter => _crackWidthPerMeter;
        public float CrackLift => _crackLift;
        public float GlowStartDamage => _glowStartDamage;
        public Color CrackGlowColor => _crackGlowColor;
        public float ShaftIntensity => _shaftIntensity;
        public float ShaftLengthShare => _shaftLengthShare;
        public float ShaftWidthShare => _shaftWidthShare;
        public float ShaftSpacingShare => _shaftSpacingShare;
        public float ShaftSinkShare => _shaftSinkShare;
        public float ShaftFlySeconds => _shaftFlySeconds;
        public Vector2 VeinEmission => _veinEmission;
        public Vector2 CrystalEmission => _crystalEmission;
        public Color CrystalGlowLightColor => _crystalGlowLightColor;
        public float GlowReferenceSize => _glowReferenceSize;
        public float GlowSizeFalloff => _glowSizeFalloff;
        public float PushedDriftDamping => _pushedDriftDamping;
        public Features.VfxModule.VfxDefinition BreakFlash => _breakFlash;
        public float BreakFlashScalePerMeter => _breakFlashScalePerMeter;
        public Features.VfxModule.VfxDefinition BreakSparks => _breakSparks;
        public float BreakSparksScalePerMeter => _breakSparksScalePerMeter;
        public float RicochetReach => _ricochetReach;
        public float RicochetDamageShare => _ricochetDamageShare;
        public float RicochetSecondsBetween => _ricochetSecondsBetween;
        public FMODUnity.EventReference ShineSound => _shineSound;
        public float ShineFullVolumeSize => _shineFullVolumeSize;
        public float ShineLeastVolume => _shineLeastVolume;
        public FMODUnity.EventReference BreakSound => _breakSound;
        public Features.CameraModule.Contracts.CameraShakeProfile BreakShake => _breakShake;
        public float BreakReachPerMeter => _breakReachPerMeter;
        public float BreakReferenceSize => _breakReferenceSize;
        public float BreakRecoilSpeed => _breakRecoilSpeed;
        public float BreakKickDegrees => _breakKickDegrees;
        public float BreakKickSeconds => _breakKickSeconds;
        public float BreakHitStopSeconds => _breakHitStopSeconds;
        public Color InnerLightColor => _innerLightColor;
        public float InnerLightIntensity => _innerLightIntensity;
        public float InnerLightRangePerMeter => _innerLightRangePerMeter;
        public float GlowFlickerDamage => _glowFlickerDamage;
        public float GlowFlickerAmount => _glowFlickerAmount;
        public float GlowFlickerSpeed => _glowFlickerSpeed;
        public float MinIdleSpinDegreesPerSecond => Mathf.Min(_idleSpinDegreesPerSecond.x, _idleSpinDegreesPerSecond.y);
        public float MaxIdleSpinDegreesPerSecond => Mathf.Max(_idleSpinDegreesPerSecond.x, _idleSpinDegreesPerSecond.y);
        public float IdleSpinRecovery => _idleSpinRecovery;
        public float SleepDistance => _sleepDistance;
        public float SleepDistancePerMeter => _sleepDistancePerMeter;
        public float RestDistance => _restDistance;
        public float RestDistancePerMeter => _restDistancePerMeter;
        public float RestSpeed => _restSpeed;
        public float RestCheckSeconds => _restCheckSeconds;
        public int FarRockChangesPerFrame => _farRockChangesPerFrame;
        public int FarRocksSentPerFrame => _farRocksSentPerFrame;
        public float FarRockMostFog => _farRockMostFog;
        public float FarRockVanishStart => _farRockVanishStart;
        public float AimWakeDistance => _aimWakeDistance;
        public float AimWakeDegrees => _aimWakeDegrees;
        public int AimWakeCount => _aimWakeCount;
        public float AimWakeSeconds => _aimWakeSeconds;
        public float ShardSpeed => _shardSpeed;
        public float ShardOverlap => _shardOverlap;
        public float ShardPushApartSpeed => _shardPushApartSpeed;
        public float MaxShardShare => _maxShardShare;
        public int ExtraRocks => _extraRocks;
        public int MostBreaksPerFrame => _mostBreaksPerFrame;
        public int PreparedRockFalls => _preparedRockFalls;
        public float RockReuseSeconds => _rockReuseSeconds;
        public int PreparedCrystals => _preparedCrystals;
        public Features.UpgradeModule.UpgradeDefinition PocketUpgrade => _pocketUpgrade;
        public float CrystalSpeed => _crystalSpeed;
        public float CrystalSpeedPerMeter => _crystalSpeedPerMeter;
        public float CrystalSlowdownSeconds => _crystalSlowdownSeconds;
        public float CrystalHoldSeconds => _crystalHoldSeconds;
        public float CrystalGapSeconds => _crystalGapSeconds;
        public bool IsCollectFlashOn => _isCollectFlashOn;
        public Color CollectFlashColor => _collectFlashColor;
        public float CollectFlashSeconds => _collectFlashSeconds;
        public float CollectKickDegrees => _collectKickDegrees;
        public float CollectKickSeconds => _collectKickSeconds;
        public FMODUnity.EventReference CollectSound => _collectSound;
        public float CollectSoundGapSeconds => _collectSoundGapSeconds;
        public float CollectPitchStepSemitones => _collectPitchStepSemitones;
        public float CollectPitchMaxSemitones => _collectPitchMaxSemitones;
        public float CollectPitchResetSeconds => _collectPitchResetSeconds;
        public float CrystalBounceStretch => _crystalBounceStretch;
        public float CrystalBouncesPerSecond => _crystalBouncesPerSecond;
        public float CrystalBounceSettleSeconds => _crystalBounceSettleSeconds;
        public float CrystalGlowPeak => _crystalGlowPeak;
        public float CrystalSpinDegreesPerSecond => _crystalSpinDegreesPerSecond;
        public DiveAsteroidSizeClass[] SizeClasses => _sizeClasses;

        // How long a crystal flies into a player this far from the rock, seconds.
        public float CrystalFlySeconds(float distance) =>
            Mathf.Min(_crystalFlySeconds + _crystalFlySecondsPerMeter * distance, _crystalMaxFlySeconds);

        // The index of the size class with this name, or -1.
        public int FindSizeClass(string className) =>
            string.IsNullOrEmpty(className) ? -1 : Array.FindIndex(_sizeClasses, sizeClass => sizeClass.Name == className);
    }
}
