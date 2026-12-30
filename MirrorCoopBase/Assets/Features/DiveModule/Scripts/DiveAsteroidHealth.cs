using System.Collections.Generic;
using Features.AudioModule;
using Features.DiveModule.Cracking;
using Features.DiveModule.Pooling;
using Features.DiveModule.Veins;
using Features.FlightFieldModule.Scripts.Rocks;
using Features.NetworkModelModule.Scripts;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // An asteroid's health: a weapon target under its own id range (its hitbox tells the shooter the id). The server
    // takes the hits and removes the rock at no health; the health is synced, so every peer darkens it the same.
    // The most health comes from the size, which every peer reads from the spawned scale. A rock that runs out bursts
    // on every peer (the field rocks' break effect: chunks of its own material and dust) just before it is removed.
    // Every hit opens a crack where it lands or deepens the crack near it; the cracks are synced too, so every peer,
    // a late one too, draws them the same.
    public sealed class DiveAsteroidHealth : NetworkBehaviour, IWeaponTarget, IDiveRockPart {
        // Asteroids keep to their own target id range (field rocks 0xF1, meteors 0x3E, pirates 0x9A, tentacles 0x7E,
        // watchers 0xA7, the debug dummy 0xDE).
        private const ulong TARGET_ID_BASE = 0xD1A0000000000000UL;

        [SerializeField] private DiveAsteroidDamageTint _tint;
        [SerializeField] private DiveAsteroidCracks _cracks;
        [SerializeField] private DiveAsteroid _asteroid;
        [SerializeField] private DiveRockGlow _glow;
        [Tooltip("The veins of a big rock; empty on one without.")]
        [SerializeField] private DiveRockVeins _veins;
        [SerializeField] private Rest.DiveRockRest _rest;

        private readonly SyncList<DiveAsteroidCrack> _crackList = new();

        [SyncVar(hook = nameof(OnHealthChanged))] private float _health;

        private DiveAsteroidFieldConfiguration _configuration;
        private IWeaponTargetRegistry _weaponTargetRegistry;
        private IFieldRockBreakEffectPool _breakEffects;
        private DiveRockBreakModel _breakModel;
        private Features.VfxModule.IVfxService _vfx;
        private IAudioService _audio;
        private DiveRockShineSound _shineSound;
        private WeaponCrushModel _crush;
        private Ricochet.DiveLaserRicochet _ricochet;
        private DiveRockRegistry _rocks;
        private DiveCrackSteps _crackSteps;
        private DiveRockPool _pool;
        private DiveRockBreakQueue _breaks;

        // Server: the rock ran out of health and is about to be removed (it is still whole and in its place).
        public event System.Action<DiveAsteroidHealth> ServerBroken;

        // Server: the player who gets the crystals of the broken rock, set before ServerBroken; 0 for nobody.
        public uint ServerCollectorNetId { get; private set; }
        // Server: how many of its crystals that player has room for.
        public int ServerCollectedCount { get; private set; }

        // Server: every player who hit the rock while it was whole: each gets its experience.
        private readonly List<PlayerKey> _serverHitters = new();
        public IReadOnlyList<PlayerKey> ServerHitters => _serverHitters;

        // Server: who hit the rock last and with what, and when it was first hit, for the run's log.
        public PlayerKey ServerLastShooter { get; private set; }
        public string ServerLastWeaponId { get; private set; } = string.Empty;
        public float ServerFirstHitTime { get; private set; } = float.PositiveInfinity;

        public Rest.DiveRockRest Rest => _rest;
        public DiveAsteroid Asteroid => _asteroid;
        public Sync.DiveRockSync Sync => _rest.Sync;
        public int VeinVariant => _veins != null ? _veins.ServerVariant : 0;
        // A piece of a broken rock, of a kind that has veins otherwise.
        private bool IsWithoutVeins => _veins != null && _veins.IsWithoutVeins;
        // Nothing hit it yet: it is as whole as when it was made.
        public bool IsUntouched =>
            _health >= MaxHealth && _crackList.Count == 0 && (_veins == null || _veins.IsUntouched);
        public ulong TargetId => TARGET_ID_BASE + netId;
        // One that is gone is in the pool, with no net id.
        public bool IsAlive => _health > 0f && netId != 0;
        // A grey anchor rock: hits do nothing to it.
        public bool IsUnbreakable =>
            _asteroid != null && _asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) && sizeClass.IsUnbreakable;
        public float Health => _health;
        public int VeinCount => _veins != null ? _veins.Count : 0;
        public int OpenVeinCount => _veins != null ? _veins.OpenCount : 0;
        public float BreakFlashScalePerMeter => _configuration.BreakFlashScalePerMeter;
        public float BreakSparksScalePerMeter => _configuration.BreakSparksScalePerMeter;
        public float MaxHealth =>
            _asteroid != null && _asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass)
                ? DiveAsteroidHealthRule.MaxHealth(sizeClass, transform.localScale.x, _configuration.HealthPerMeter, IsWithoutVeins)
                : DiveAsteroidHealthRule.MaxHealth(transform.localScale.x, _configuration.HealthPerMeter);

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration,
                                        IWeaponTargetRegistry weaponTargetRegistry,
                                        IFieldRockBreakEffectPool breakEffects,
                                        DiveRockBreakModel breakModel,
                                        Features.VfxModule.IVfxService vfx,
                                        IAudioService audio,
                                        WeaponCrushModel crush,
                                        Ricochet.DiveLaserRicochet ricochet,
                                        DiveRockRegistry rocks,
                                        DiveCrackSteps crackSteps,
                                        DiveRockPool pool,
                                        DiveRockBreakQueue breaks) {
            _pool = pool;
            _breaks = breaks;
            _crackSteps = crackSteps;
            _rocks = rocks;
            _ricochet = ricochet;
            _crush = crush;
            _configuration = configuration;
            _weaponTargetRegistry = weaponTargetRegistry;
            _breakEffects = breakEffects;
            _breakModel = breakModel;
            _vfx = vfx;
            _audio = audio;
            _shineSound = new DiveRockShineSound(audio, configuration.ShineSound);
        }

        public override void OnStartServer() {
            _health = MaxHealth;
            _weaponTargetRegistry.Register(TargetId, this);
            _rocks.Register(this);
        }

        public override void OnStopServer() {
            _weaponTargetRegistry.Unregister(TargetId);
            _rocks.Unregister(this);
        }

        public override void OnStartClient() {
            _crackList.Callback += OnCracksChanged;
            ShowDamage();
            ShowCracks();
        }

        public override void OnStopClient() {
            _crackList.Callback -= OnCracksChanged;
            _shineSound?.Dispose();
        }

        public void ResetToNew() {
            ServerBroken = null;
            ServerCollectorNetId = 0;
            ServerCollectedCount = 0;
            ServerLastShooter = default;
            ServerLastWeaponId = string.Empty;
            ServerFirstHitTime = float.PositiveInfinity;
            _crackList.Reset();
        }

        // A rock of a saved run: it was this far broken. Its cracks are not saved.
        [Server]
        public void ServerRestoreHealth(float health) =>
            _health = Mathf.Clamp(health, 1f, MaxHealth);

        // Runs only while the rock sounds: most rocks of the field are never touched.
        private void Update() {
            _shineSound?.Advance(transform.position, Time.deltaTime / Mathf.Max(_configuration.ShaftFlySeconds, 0.01f));
            enabled = _shineSound != null && _shineSound.IsPlaying;
        }

        private void OnDestroy() =>
            _shineSound?.Dispose();

        public void ServerReceiveHit(in WeaponHit hit) {
            if (hit.Ricochets > 0)
                _ricochet.ServerReport(this, hit);

            if (IsUnbreakable || IsAlive == false)
                return;

            ServerLastShooter = hit.Shooter;
            RememberHitter(hit.Shooter);
            ServerLastWeaponId = hit.WeaponId;
            // A weapon that breaks by time takes a share of the rock, whatever its size.
            float crushed = hit.DurabilityShare * MaxHealth;
            if (IsAlive && crushed > hit.Damage)
                _crush.Report(hit.Shooter, hit.CrushAirSeconds);
            float damage = Mathf.Max(hit.Damage, crushed);
            if (IsAlive && _veins != null && _veins.ServerTryHit(hit, damage, out float damageLeft)) {
                if (IsAlive == false || damageLeft <= 0f)
                    return;
                // The vein is open: the rest of the hit falls on the stone.
                damage = damageLeft;
            }

            // With no veins to look for, its stone takes the whole hit.
            if (IsWithoutVeins == false)
                damage *= hit.PlainDamageShare;
            if (IsAlive)
                ServerCrack(transform.InverseTransformPoint(hit.Point), damage);
            ServerDamage(damage);
        }

        private void RememberHitter(PlayerKey player) {
            if (IsAlive && player.IsEmpty == false && _serverHitters.Contains(player) == false)
                _serverHitters.Add(player);
        }

        // On any peer: what a hit at the point does.
        public WeaponHitKind HitKindAt(Vector3 point) {
            if (IsUnbreakable)
                return WeaponHitKind.None;

            return _veins != null && _veins.IsVeinAt(point) ? WeaponHitKind.WeakSpot : WeaponHitKind.Plain;
        }

        // On every peer that shows the shot.
        public void PresentImpact(Vector3 point, Vector3 normal) {
            if (_veins != null && _veins.IsVeinAt(point))
                _veins.PlayHit(point, normal);
        }

        // A holder of a weapon that breaks rocks by landing on them: a rock with veins opens its nearest one, any other
        // breaks whole.
        [Server]
        public void ServerBreakByLanding(Vector3 point, PlayerKey holder, string weaponId) {
            if (IsUnbreakable || IsAlive == false)
                return;

            ServerLastShooter = holder;
            RememberHitter(holder);
            ServerLastWeaponId = weaponId;
            if (IsAlive && (_veins == null || _veins.ServerOpenNearest(point) == false))
                ServerDamage(_health);
        }

        // Something heavy hit it here: it cracks there, veins or not.
        [Server]
        public void ServerDamageAt(Vector3 point, float damage) {
            if (IsAlive == false || IsUnbreakable)
                return;

            ServerCrack(transform.InverseTransformPoint(point), damage);
            ServerDamage(damage);
        }

        [Server]
        private void ServerCrack(Vector3 localPoint, float damage) {
            // The rock's own space is scaled by its size, so a share of the size is that distance in it.
            int index = DiveAsteroidCrackRule.CrackAt(_crackList, localPoint, _configuration.CrackMergeShare);
            if (index < 0 && _crackList.Count < _configuration.MaxCracks) {
                _crackList.Add(new DiveAsteroidCrack(localPoint, damage));
                return;
            }
            if (index < 0)
                index = DiveAsteroidCrackRule.CrackAt(_crackList, localPoint, float.MaxValue);
            DiveAsteroidCrack crack = _crackList[index];
            _crackList[index] = new DiveAsteroidCrack(crack.LocalPoint, crack.Damage + damage);
        }

        [Server]
        public void ServerDamage(float damage) {
            if (IsAlive == false || IsUnbreakable)
                return;

            ServerFirstHitTime = Mathf.Min(ServerFirstHitTime, Time.time);
            _health = DiveAsteroidHealthRule.AfterHit(_health, damage);
            if (IsAlive == false)
                _breaks.ServerBreak(this);
        }

        // Out of health and its turn has come (DiveRockBreakQueue): it bursts and is gone.
        [Server]
        public void ServerFallApart() {
            ServerCollectorNetId = DiveCrystalCollector.ServerFindNearest(transform.position);
            ServerCollectedCount = _asteroid != null && _asteroid.TryGetSizeClass(out DiveAsteroidSizeClass sizeClass)
                ? DiveCrystalCollector.ServerCountFitting(ServerCollectorNetId, sizeClass.CrystalCount)
                : 0;
            // The host shares this object with its server, so it bursts the rock now: the call below would reach it only
            // after the removal. The others get the call before the removal message, so they still have the rock.
            if (isClient)
                Burst(ServerCollectorNetId, ServerCollectedCount);
            RpcBreak(ServerCollectorNetId, ServerCollectedCount);
            ServerBroken?.Invoke(this);
            _pool.ServerRemove(this);
        }

        [ClientRpc]
        private void RpcBreak(uint collectorNetId, int collectedCount) {
            if (isServer == false)
                Burst(collectorNetId, collectedCount);
        }

        private void Burst(uint collectorNetId, int collectedCount) {
            Renderer rock = _tint.Renderer;
            Bounds bounds = rock.bounds;
            float diameter = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            _breakEffects.Play(null, bounds.center, diameter, _tint.PieceMaterial, withDust: false);
            ReportBreak(bounds.center, diameter, collectorNetId, collectedCount);
            _audio?.PlayOneShot(_configuration.BreakSound, bounds.center);
            if (_vfx != null && _configuration.BreakFlash != null)
                _vfx.Play(_configuration.BreakFlash, bounds.center, Quaternion.identity,
                    diameter * _configuration.BreakFlashScalePerMeter);
            if (_vfx != null && _configuration.BreakSparks != null)
                _vfx.Play(_configuration.BreakSparks, bounds.center, Quaternion.identity,
                    diameter * _configuration.BreakSparksScalePerMeter);
        }

        private void ReportBreak(Vector3 point, float diameter, uint collectorNetId, int collectedCount) {
            DiveAsteroidSizeClass sizeClass = default;
            if (_asteroid != null)
                _asteroid.TryGetSizeClass(out sizeClass);
            Vector3 velocity = TryGetComponent(out Rigidbody body) && body.isKinematic == false
                ? body.linearVelocity
                : Vector3.zero;
            _breakModel?.Report(new DiveRockBreak(point, diameter, sizeClass, velocity, collectorNetId,
                collectedCount));
        }

        // What an untouched rock of this kind wears on that renderer; asked of the prefab, for a rock with no object.
        public Material UntouchedMaterialOf(Renderer renderer, in DiveAsteroidSizeClass sizeClass, DiveRockMaterials materials,
            DiveAsteroidFieldConfiguration configuration) {
            if (sizeClass.IsUnbreakable && _tint.IsTinted(renderer))
                return DiveAsteroidDamageTint.Replaced(renderer.sharedMaterial, configuration.UnbreakableColor, materials);

            return _glow != null ? _glow.UntouchedMaterialOf(renderer, materials, configuration) : renderer.sharedMaterial;
        }

        private void OnHealthChanged(float previous, float current) =>
            ShowDamage();

        private void OnCracksChanged(SyncList<DiveAsteroidCrack>.Operation operation, int index,
                                     DiveAsteroidCrack previous, DiveAsteroidCrack current) =>
            ShowCracks();

        private void ShowCracks() {
            if (_cracks != null && _cracks.Show(_crackList, transform, MaxHealth, (int)netId, _configuration, _crackSteps)
                && _crackSteps.IsOn && _glow != null)
                _glow.Flash();
            if (_glow != null)
                _glow.ShowHits(_crackList, MaxHealth);
        }

        // As loud as the rock is bright, and a smaller rock is quieter.
        private float ShineVolume(float damage) =>
            DiveAsteroidHealthRule.Glow(damage, _configuration.GlowStartDamage)
            * DiveRockGlowSize.LoudestShine(transform.localScale.x, _configuration.ShineFullVolumeSize, _configuration.ShineLeastVolume);

        private void ShowDamage() {
            float damage = DiveAsteroidHealthRule.Damage(_health, MaxHealth);
            if (IsUnbreakable)
                _tint.Replace(_configuration.UnbreakableColor);
            else
                _tint.Show(DiveAsteroidHealthRule.Tint(damage, _configuration.BrokenTint));
            if (_glow != null)
                _glow.Show(damage, _configuration);
            _shineSound?.Show(IsAlive ? ShineVolume(damage) : 0f);
            enabled = _shineSound != null && _shineSound.IsPlaying;
        }
    }
}
