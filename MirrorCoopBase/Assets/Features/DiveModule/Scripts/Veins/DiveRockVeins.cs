using System.Collections.Generic;
using Features.AudioModule;
using Features.DiveModule.Geology;
using Features.DiveModule.Pooling;
using Features.RunLogModule.Contracts;
using Features.VfxModule;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Veins {
    // A big rock's veins: hot cracks in its bare stone, where it breaks much faster than anywhere else. The server picks them
    // among the spots baked into the prefab at the spawn and takes the hits near one: each does more damage to the rock
    // until the vein is used up and open, plain stone from then on. A piece of a broken rock has none. Synced; DiveRockVeinLight
    // shows them on every peer.
    public sealed class DiveRockVeins : NetworkBehaviour, IDiveRockPart {
        // A rock's veins lie in one of so many layouts, so the far rocks of a kind can be drawn in a few goes.
        public const int VARIANT_COUNT = 4;

        [SerializeField] private DiveAsteroid _asteroid;
        [SerializeField] private DiveAsteroidHealth _health;
        [SerializeField] private DiveRockVeinLight _light;
        [Tooltip("Where a vein can lie, in the rock's own space: bare stone that sticks out, away from the crystals.")]
        [SerializeField] private Vector3[] _stoneSpots = System.Array.Empty<Vector3>();

        private readonly SyncList<DiveRockVein> _veins = new();

        private DiveRockVeinConfiguration _configuration;
        private IVfxService _vfx;
        private IRunLog _runLog;
        private IAudioService _audio;
        // Server: what the rock will have after the hit that changes a vein now.
        private float _rockHealthAfterHit;
        // Synced, for every peer counts the rock's health by whether it has veins.
        [SyncVar] private int _variant = DiveAsteroidPlacement.ANY_VEINS;

        // Server: which layout the veins lie in.
        public int ServerVariant => _variant;
        // The rock came without veins, though its kind has them.
        public bool IsWithoutVeins => _variant == DiveAsteroidPlacement.NO_VEINS;
        public int Count => _veins.Count;
        public int OpenCount => DiveRockVeinRule.CountOpen(_veins);
        public DiveRockVein this[int index] => _veins[index];
        private float VeinHealth =>
            _asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) ? sizeClass.VeinHealth : 0f;
        private float VeinDamage =>
            _asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) ? sizeClass.VeinDamage : 0f;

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

        public void ResetToNew() {
            _veins.Reset();
            _variant = DiveAsteroidPlacement.ANY_VEINS;
        }

        // Before the spawn.
        public void ServerSetVariant(int variant) =>
            _variant = variant;

        // This renderer draws the veins.
        public bool IsLight(Renderer renderer) =>
            _light.Draws(renderer);

        // Asked of the prefab too, for a rock with no object.
        public void PickSpots(in DiveAsteroidSizeClass sizeClass, int variant, List<Vector3> spots) {
            int count = variant == DiveAsteroidPlacement.NO_VEINS
                ? 0
                : Mathf.Min(sizeClass.VeinCount, DiveGeologyRockSkin.MAX_VEINS);
            DiveRockVeinRule.PickSpots(_stoneSpots, count, (variant + 0.5f) / VARIANT_COUNT, spots);
        }

        public override void OnStartServer() {
            if (_variant == DiveAsteroidPlacement.ANY_VEINS)
                _variant = Random.Range(0, VARIANT_COUNT);
            if (_asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            var spots = new List<Vector3>();
            PickSpots(sizeClass, _variant, spots);
            foreach (Vector3 spot in spots)
                _veins.Add(new DiveRockVein(spot, 1f));
        }

        public override void OnStartClient() {
            _veins.Callback += OnVeinsChanged;
            _light.Place(_veins, _configuration);
        }

        public override void OnStopClient() =>
            _veins.Callback -= OnVeinsChanged;

        // On any peer: a hit at the point goes into a closed vein.
        public bool IsVeinAt(Vector3 point) =>
            ClosedVeinAt(point) != DiveRockVeinRule.NO_VEIN;

        // The vein spits hot sparks where a shot struck it.
        public void PlayHit(Vector3 point, Vector3 normal) {
            if (_configuration.HitEffect == null)
                return;

            Vector3 up = normal.sqrMagnitude > 0f ? normal : Vector3.up;
            _vfx.Play(_configuration.HitEffect, point, Quaternion.FromToRotation(Vector3.up, up), _configuration.HitEffectScale);
        }

        private int ClosedVeinAt(Vector3 point) =>
            DiveRockVeinRule.ClosedVeinAt(_veins, transform.InverseTransformPoint(point), _configuration.HitReachShare);

        // A hit near a closed vein does the vein's damage to the rock at once and uses the vein up; what it has beyond that is
        // left for the plain stone. False: the hit struck plain stone.
        [Server]
        public bool ServerTryHit(in WeaponHit hit, float damage, out float damageLeft) {
            damageLeft = damage;
            int index = ClosedVeinAt(hit.Point);
            if (index == DiveRockVeinRule.NO_VEIN)
                return false;

            DiveRockVeinStrike strike = DiveRockVeinRule.Strike(_veins[index].HealthShare, damage, VeinHealth, VeinDamage);
            damageLeft = strike.DamageLeft;
            ServerStrike(index, strike, damageLeft * hit.PlainDamageShare);
            return true;
        }

        // Opens the closed vein nearest to the point at once, with the damage it had left; false: none is left.
        [Server]
        public bool ServerOpenNearest(Vector3 point) {
            int index = DiveRockVeinRule.ClosedVeinAt(_veins, transform.InverseTransformPoint(point), float.MaxValue);
            if (index == DiveRockVeinRule.NO_VEIN)
                return false;

            ServerStrike(index, DiveRockVeinRule.Strike(_veins[index].HealthShare, float.MaxValue, VeinHealth, VeinDamage), 0f);
            return true;
        }

        private void ServerStrike(int index, in DiveRockVeinStrike strike, float plainDamage) {
            _rockHealthAfterHit = DiveAsteroidHealthRule.AfterHit(_health.Health, strike.RockDamage + plainDamage);
            _veins[index] = new DiveRockVein(_veins[index].LocalPoint, strike.HealthShare);
            if (_veins[index].IsOpen)
                ServerReportOpened();
            _health.ServerDamage(strike.RockDamage);
        }

        private void ServerReportOpened() {
            int open = OpenCount;
            _runLog.Write("vein_opened", _health.ServerLastShooter,
                $"tool={_health.ServerLastWeaponId} open={open} of={_veins.Count} rock_size={transform.localScale.x:0}");
            _runLog.Count("veins", _health.ServerLastShooter);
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
            // A vein that breaks the rock is silent: the rock has the same sound at full volume. On the server the hit's
            // damage comes right after this.
            float rockHealth = isServer ? _rockHealthAfterHit : _health.Health;
            if (rockHealth > 0f)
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
