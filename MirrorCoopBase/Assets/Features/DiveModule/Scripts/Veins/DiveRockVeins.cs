using Features.RunLogModule.Contracts;
using Features.VfxModule;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Veins {
    // A big rock's veins: glowing spots where it breaks much faster than through its plain stone. The server lays them
    // over the surface at the spawn and takes the hits near one; an open vein takes its share of the rock's health with it,
    // so the last one breaks the rock. Synced; every peer shows them through the marks on the prefab.
    public sealed class DiveRockVeins : NetworkBehaviour {
        [SerializeField] private DiveAsteroid _asteroid;
        [SerializeField] private DiveAsteroidHealth _health;
        [SerializeField] private Collider _surface;
        [Tooltip("The looks, one per vein; the spare ones stay off. A size class never gets more veins than these.")]
        [SerializeField] private DiveRockVeinMark[] _marks;

        private readonly SyncList<DiveRockVein> _veins = new();

        private DiveRockVeinConfiguration _configuration;
        private IVfxService _vfx;
        private IRunLog _runLog;

        public int Count => _veins.Count;
        public int OpenCount => DiveRockVeinRule.CountOpen(_veins);
        public DiveRockVein this[int index] => _veins[index];

        [Inject]
        private void InjectDependencies(DiveRockVeinConfiguration configuration, IVfxService vfx, IRunLog runLog) {
            _configuration = configuration;
            _vfx = vfx;
            _runLog = runLog;
        }

        public override void OnStartServer() {
            if (_asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            // The rock got its size after it was made: its collider must have it before the veins are laid on it.
            Physics.SyncTransforms();
            int count = Mathf.Min(sizeClass.VeinCount, _marks.Length);
            Quaternion turn = Random.rotationUniform;
            Vector3 centre = _surface.bounds.center;
            for (int i = 0; i < count; i++) {
                if (DiveRockSurface.Project(_surface, centre + turn * DiveRockVeinRule.Direction(i, count), out Vector3 point,
                        out Vector3 normal))
                    _veins.Add(new DiveRockVein(transform.InverseTransformPoint(point),
                        transform.InverseTransformDirection(normal), 1f));
            }
        }

        public override void OnStartClient() {
            _veins.Callback += OnVeinsChanged;
            for (int i = 0; i < _marks.Length; i++) {
                if (i < _veins.Count)
                    _marks[i].Place(_veins[i], _surface, transform.lossyScale.x, (int)netId * 31 + i, _configuration);
                else
                    _marks[i].Hide();
            }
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
            _veins[index] = new DiveRockVein(vein.LocalPoint, vein.LocalNormal, healthShare);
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
            if (operation != SyncList<DiveRockVein>.Operation.OP_SET || index >= _marks.Length)
                return;

            _marks[index].Show(current.HealthShare);
            if (current.IsOpen && previous.IsOpen == false)
                PlayOpening(transform.TransformPoint(current.LocalPoint), transform.TransformDirection(current.LocalNormal));
        }

        private void PlayOpening(Vector3 point, Vector3 normal) {
            float size = transform.lossyScale.x * _configuration.OpenEffectShare;
            Quaternion outward = Quaternion.LookRotation(normal);
            if (_configuration.OpenFlash != null)
                _vfx.Play(_configuration.OpenFlash, point, outward, size * _health.BreakFlashScalePerMeter);
            if (_configuration.OpenSparks != null)
                _vfx.Play(_configuration.OpenSparks, point, outward, size * _health.BreakSparksScalePerMeter);
        }
    }
}
