using Features.ExplosionModule.Darkness;
using Features.ScreenShakeModule;
using FMODUnity;
using Features.VfxModule;
using UnityEngine;

namespace Features.ExplosionModule.Configuration {
    // One kind of explosion (small, medium, large...) as data: how far its wave goes, how fast it spreads, how hard it
    // throws what it reaches and how long a ragdoll lies limp. A new kind is a new asset in the configuration's list.
    [CreateAssetMenu(fileName = "ExplosionPreset", menuName = "Explosion/Preset")]
    public sealed class ExplosionPreset : ScriptableObject {
        [Tooltip("Name shown on the debug window's button.")]
        [SerializeField] private string _displayName = "Explosion";
        [Tooltip("The wave stops at this distance from the centre, m.")]
        [SerializeField, Min(0.1f)] private float _radius = 5f;
        [Tooltip("How fast the wave's front spreads from the centre, m/s.")]
        [SerializeField, Min(0.1f)] private float _waveSpeed = 30f;
        [Tooltip("Velocity change given to a body right at the centre, m/s; farther away it is this times the falloff.")]
        [SerializeField, Min(0f)] private float _centerSpeed = 15f;
        [Tooltip("Share of the centre speed (0..1) by distance from the centre as a share of the radius (0..1).")]
        [SerializeField] private AnimationCurve _falloff = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        [Tooltip("Tips the throw up: the direction is outward + up times this, normalized.")]
        [SerializeField, Min(0f)] private float _upwardShare = 0.5f;
        [Tooltip("The wave pulls bodies in to the centre instead of throwing them away (the binding bomb); the upward share is not used then.")]
        [SerializeField] private bool _pullsIn;
        [Tooltip("How much of the speed turns bodies round the centre about the world's up (the black hole's swirl); 0: none.")]
        [SerializeField, Min(0f)] private float _swirlShare;
        [Tooltip("How long a ragdoll the wave reaches lies limp, s, before it gets up.")]
        [SerializeField, Min(0f)] private float _knockdownSeconds = 2f;
        [Tooltip("A ragdoll is knocked down only where the falloff share is at least this; farther it is only pushed.")]
        [SerializeField, Range(0f, 1f)] private float _knockdownMinShare = 0.2f;
        [Header("Look")]
        [Tooltip("The effect played where it goes off, on each peer by itself.")]
        [SerializeField] private VfxDefinition _effect;
        [Tooltip("The effect's size; 1 is its prefab's own.")]
        [SerializeField, Min(0.01f)] private float _effectScale = 1f;
        [Tooltip("The effects played instead when it goes off on wide flat ground, one of them at random each time. Empty: always the effect above.")]
        [SerializeField] private VfxDefinition[] _groundEffects = new VfxDefinition[0];
        [Tooltip("The ground effect's size; 1 is its prefab's own.")]
        [SerializeField, Min(0.01f)] private float _groundEffectScale = 1f;
        [Tooltip("The ground must be flat this far around the centre, m, for the ground effect: nearer an edge the effect above plays.")]
        [SerializeField, Min(0f)] private float _groundFlatRadius = 2f;
        [Tooltip("The screen shake of a player who sees it go off.")]
        [SerializeField] private ScreenShakeProfile _shake;
        [Tooltip("A second, longer and weaker shake that goes on after the first. Empty: none.")]
        [SerializeField] private ScreenShakeProfile _rumble;
        [Tooltip("The shake is full at the centre and fades to nothing at this distance from the camera, m.")]
        [SerializeField, Min(0.1f)] private float _shakeDistance = 25f;
        [Tooltip("The impact frame: the whole view flashes black and white for a moment, its rays from the blast. Empty: none.")]
        [SerializeField] private VfxDefinition _impactFrame;
        [Tooltip("The impact frame's size per metre from the camera to the blast, so it fills the view at any distance.")]
        [SerializeField, Min(0f)] private float _impactFrameScalePerMeter = 0.08f;
        [Tooltip("The sky and the view going dark round it (a huge one only). Empty: nothing changes.")]
        [SerializeField] private ExplosionDarkness _darkness;
        [Tooltip("How bright the darkness' own light is for this one, as a share of the light in its prefab.")]
        [SerializeField, Min(0f)] private float _lightShare = 1f;
        [Tooltip("That light stands this high over the centre, m: over the surface a blast went off on.")]
        [SerializeField, Min(0f)] private float _lightHeight;
        [Tooltip("In a scene with a stage of its own (a planet to blow up) the stage plays instead.")]
        [SerializeField] private bool _usesStage;
        [Tooltip("The debug window sets this one off this far in front of the camera, m; 0: the configuration's distance.")]
        [SerializeField, Min(0f)] private float _debugDistance;
        [Header("Sound")]
        [Tooltip("The FMOD event played where it goes off, on each peer by itself. Empty: no sound.")]
        [SerializeField] private EventReference _sound;
        [Tooltip("A blast farther than this from the camera is heard from its direction as if it were this far, m. 0: from where it is, so it fades out over the event's own distance.")]
        [SerializeField, Min(0f)] private float _maxSoundDistance;

        public string DisplayName => _displayName;
        public float Radius => _radius;
        public float WaveSpeed => _waveSpeed;
        public float CenterSpeed => _centerSpeed;
        public float UpwardShare => _upwardShare;
        public bool PullsIn => _pullsIn;
        public float SwirlShare => _swirlShare;
        public float KnockdownSeconds => _knockdownSeconds;
        public float KnockdownMinShare => _knockdownMinShare;
        public VfxDefinition Effect => _effect;
        public float EffectScale => _effectScale;
        public float GroundEffectScale => _groundEffectScale;
        public float GroundFlatRadius => _groundFlatRadius;
        public ScreenShakeProfile Shake => _shake;
        public ScreenShakeProfile Rumble => _rumble;
        public VfxDefinition ImpactFrame => _impactFrame;
        public float ImpactFrameScalePerMeter => _impactFrameScalePerMeter;
        public ExplosionDarkness Darkness => _darkness;
        public float LightShare => _lightShare;
        public float LightHeight => _lightHeight;
        public bool UsesStage => _usesStage;
        public float DebugDistance => _debugDistance;
        public float ShakeDistance => _shakeDistance;
        public EventReference Sound => _sound;
        public float MaxSoundDistance => _maxSoundDistance;

        // The same kind of explosion, by the asset's name and not by reference: in a player build a preset referenced from a
        // scene, a prefab or a weapon asset is a copy of its own, apart from the one another bundle holds.
        public bool IsSameAs(ExplosionPreset other) =>
            other != null && (other == this || string.Equals(other.name, name, System.StringComparison.Ordinal));

        // One of the ground effects at random; null when there is none.
        public VfxDefinition PickGroundEffect() =>
            _groundEffects.Length > 0 ? _groundEffects[Random.Range(0, _groundEffects.Length)] : null;

        // The falloff share at this distance from the centre: the curve's value inside the radius, 0 past it.
        public float ShareAt(float distance) {
            if (distance > _radius)
                return 0f;

            return Mathf.Clamp01(_falloff.Evaluate(distance / _radius));
        }
    }
}
