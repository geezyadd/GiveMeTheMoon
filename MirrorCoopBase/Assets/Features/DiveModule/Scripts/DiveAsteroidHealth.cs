using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // An asteroid's health: a weapon target under its own id range (its hitbox tells the shooter the id). The server
    // takes the hits and removes the rock at no health; the health is synced, so every peer darkens it the same.
    // The most health comes from the size, which every peer reads from the spawned scale.
    public sealed class DiveAsteroidHealth : NetworkBehaviour, IWeaponTarget {
        // Asteroids keep to their own target id range (field rocks 0xF1, meteors 0x3E, pirates 0x9A, tentacles 0x7E,
        // watchers 0xA7, the debug dummy 0xDE).
        private const ulong TARGET_ID_BASE = 0xD1A0000000000000UL;

        [SerializeField] private DiveAsteroidDamageTint _tint;

        [SyncVar(hook = nameof(OnHealthChanged))] private float _health;

        private DiveAsteroidFieldConfiguration _configuration;
        private IWeaponTargetRegistry _weaponTargetRegistry;

        public ulong TargetId => TARGET_ID_BASE + netId;
        public bool IsAlive => _health > 0f;
        public float Health => _health;
        public float MaxHealth => DiveAsteroidHealthRule.MaxHealth(transform.localScale.x, _configuration.HealthPerMeter);

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration,
                                        IWeaponTargetRegistry weaponTargetRegistry) {
            _configuration = configuration;
            _weaponTargetRegistry = weaponTargetRegistry;
        }

        public override void OnStartServer() {
            _health = MaxHealth;
            _weaponTargetRegistry.Register(TargetId, this);
        }

        public override void OnStopServer() =>
            _weaponTargetRegistry.Unregister(TargetId);

        public override void OnStartClient() =>
            ShowDamage();

        public void ServerReceiveHit(in WeaponHit hit) =>
            ServerDamage(hit.Damage);

        [Server]
        public void ServerDamage(float damage) {
            if (IsAlive == false)
                return;

            _health = DiveAsteroidHealthRule.AfterHit(_health, damage);
            if (IsAlive == false)
                NetworkServer.Destroy(gameObject);
        }

        private void OnHealthChanged(float previous, float current) =>
            ShowDamage();

        private void ShowDamage() =>
            _tint.Show(DiveAsteroidHealthRule.Tint(DiveAsteroidHealthRule.Damage(_health, MaxHealth),
                _configuration.BrokenTint));
    }
}
