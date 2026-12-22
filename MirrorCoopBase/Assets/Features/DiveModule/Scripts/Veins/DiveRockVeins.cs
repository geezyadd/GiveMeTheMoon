using System.Collections.Generic;
using Features.AudioModule;
using Features.RunLogModule.Contracts;
using Features.VfxModule;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Veins {
    // A big rock's veins: spots light comes out of, where it breaks much faster than through its plain stone. The server picks
    // them among the roots of the rock's light shafts at the spawn and takes the hits near one; an open vein takes its share
    // of the rock's health with it, so the last one breaks the rock. Synced; DiveRockVeinLight shows them on every peer.
    public sealed class DiveRockVeins : NetworkBehaviour {
        // A rock's veins lie in one of so many layouts, so the far rocks of a kind can be drawn in a few goes.
        public const int VARIANT_COUNT = 4;

        // Four sides of four corners: see DiveCrystalRockShaftBaker.
        private const int VERTICES_PER_SHAFT = 16;

        [SerializeField] private DiveAsteroid _asteroid;
        [SerializeField] private DiveAsteroidHealth _health;
        [SerializeField] private DiveRockVeinLight _light;
        [Tooltip("The rock's light shafts (its mesh is baked by Tools/Dive/Bake crystal rock shafts): the veins are where they stand.")]
        [SerializeField] private MeshFilter _shafts;

        private readonly SyncList<DiveRockVein> _veins = new();

        private DiveRockVeinConfiguration _configuration;
        private IVfxService _vfx;
        private IRunLog _runLog;
        private IAudioService _audio;
        private int _variant = DiveAsteroidPlacement.ANY_VEINS;

        // Server: which layout the veins lie in.
        public int ServerVariant => _variant;
        public int Count => _veins.Count;
        public int OpenCount => DiveRockVeinRule.CountOpen(_veins);
        public DiveRockVein this[int index] => _veins[index];

        public bool IsUntouched {
            get {
                for (int i = 0; i < _veins.Count; i++)
                    if (_veins[i].HealthShare < 1f)
                        return false;
                return true;
            }
        }

        [Inject]
        private void InjectDependencies(DiveRockVeinConfiguration configuration, IVfxService vfx, IRunLog runLog,
            IAudioService audio) {
            _configuration = configuration;
            _vfx = vfx;
            _runLog = runLog;
            _audio = audio;
        }

        // Before the spawn.
        public void ServerSetVariant(int variant) =>
            _variant = variant;

        // The light this renderer shows is the veins'.
        public bool IsLight(Renderer renderer) =>
            _light.IsShaft(renderer);

        // Asked of the prefab too, for a rock with no object.
        public void PickSpots(in DiveAsteroidSizeClass sizeClass, int variant, DiveRockVeinConfiguration configuration,
            List<Vector3> spots) =>
            DiveRockVeinRule.PickSpots(ShaftRoots(), Mathf.Min(sizeClass.VeinCount, DiveRockVeinLight.MAX_VEINS),
                configuration.LightReachShare, (variant + 0.5f) / VARIANT_COUNT, spots);

        public override void OnStartServer() {
            if (_variant == DiveAsteroidPlacement.ANY_VEINS)
                _variant = Random.Range(0, VARIANT_COUNT);
            if (_asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            var spots = new List<Vector3>();
            PickSpots(sizeClass, _variant, _configuration, spots);
            foreach (Vector3 spot in spots)
                _veins.Add(new DiveRockVein(spot, 1f));
        }

        // Every vertex of a shaft lies at its root, in the rock's own space.
        private List<Vector3> ShaftRoots() {
            Vector3[] vertices = _shafts.sharedMesh.vertices;
            var roots = new List<Vector3>(vertices.Length / VERTICES_PER_SHAFT);
            for (int i = 0; i < vertices.Length; i += VERTICES_PER_SHAFT)
                roots.Add(vertices[i]);
            return roots;
        }

        public override void OnStartClient() {
            _veins.Callback += OnVeinsChanged;
            _light.Place(_veins, _configuration);
        }

        public override void OnStopClient() =>
            _veins.Callback -= OnVeinsChanged;

        // A hit near a closed vein goes into it; false: the hit struck plain stone.
        [Server]
        public bool ServerTryHit(in WeaponHit hit, float damage) {
            int index = DiveRockVeinRule.ClosedVeinAt(_veins, transform.InverseTransformPoint(hit.Point),
                _configuration.HitReachShare);
            if (index == DiveRockVeinRule.NO_VEIN)
                return false;

            DiveRockVein vein = _veins[index];
            float health = DiveRockVeinRule.Health(_health.MaxHealth, _veins.Count, _configuration.DamageMultiplier);
            float left = Mathf.Max(0f, vein.HealthShare - damage / Mathf.Max(health, 0.0001f));
            ServerSetHealth(index, left);
            return true;
        }

        // Opens the closed vein nearest to the point at once, whatever health it has; false: none is left.
        [Server]
        public bool ServerOpenNearest(Vector3 point) {
            int index = DiveRockVeinRule.ClosedVeinAt(_veins, transform.InverseTransformPoint(point), float.MaxValue);
            if (index == DiveRockVeinRule.NO_VEIN)
                return false;

            ServerSetHealth(index, 0f);
            return true;
        }

        private void ServerSetHealth(int index, float healthShare) {
            DiveRockVein vein = _veins[index];
            _veins[index] = new DiveRockVein(vein.LocalPoint, healthShare);
            if (healthShare > 0f)
                return;

            int open = OpenCount;
            _runLog.Write("vein_opened", _health.ServerLastShooter,
                $"tool={_health.ServerLastWeaponId} open={open} of={_veins.Count} rock_size={transform.localScale.x:0}");
            _runLog.Count("veins", _health.ServerLastShooter);
            _health.ServerDamage(open == _veins.Count ? _health.Health : _health.MaxHealth / _veins.Count);
        }

        private void OnVeinsChanged(SyncList<DiveRockVein>.Operation operation, int index, DiveRockVein previous,
            DiveRockVein current) {
            if (operation != SyncList<DiveRockVein>.Operation.OP_SET)
                return;

            _light.Show(index, current);
            if (current.IsOpen && previous.IsOpen == false)
                PlayOpening(transform.TransformPoint(current.LocalPoint), transform.TransformDirection(current.LocalPoint));
        }

        private void PlayOpening(Vector3 point, Vector3 outOfRock) {
            // The last vein breaks the rock, which has the same sound at full volume.
            if (OpenCount < _veins.Count)
                _audio.PlayOneShot(_configuration.OpenSound, point, _configuration.OpenSoundVolume);

            float size = transform.lossyScale.x * _configuration.OpenEffectShare;
            Quaternion outward = Quaternion.LookRotation(outOfRock);
            if (_configuration.OpenFlash != null)
                _vfx.Play(_configuration.OpenFlash, point, outward, size * _health.BreakFlashScalePerMeter);
            if (_configuration.OpenSparks != null)
                _vfx.Play(_configuration.OpenSparks, point, outward, size * _health.BreakSparksScalePerMeter);
        }
    }
}
