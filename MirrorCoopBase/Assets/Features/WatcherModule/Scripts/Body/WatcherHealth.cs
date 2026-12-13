using Features.WatcherModule.Configuration;
using Features.WatcherModule.Core;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.WatcherModule.Body {
    // A watcher's health, on the server, synced to everyone, and a weapon target under its own id range (its hitbox
    // tells the shooter the id). Every hit that hurts it counts up the synced hit count, so every peer plays the hit.
    public sealed class WatcherHealth : NetworkBehaviour, IWeaponTarget {
        // Watchers keep to their own target id range (field rocks 0xF1, meteors 0x3E, pirates 0x9A, tentacles 0x7E,
        // the debug dummy 0xDE).
        private const ulong TARGET_ID_BASE = 0xA7C0000000000000UL;

        // Shown in the inspector so a tester can watch it go down.
        [SyncVar, SerializeField] private float _health;
        [SyncVar] private int _hitCount;

        private IWeaponTargetRegistry _weaponTargetRegistry;
        private IWatcherDamageRule _watcherDamageRule;
        private WatcherConfiguration _watcherConfiguration;

        public ulong TargetId => TARGET_ID_BASE + netId;
        public bool IsAlive => _health > 0f;
        public int HitCount => _hitCount;

        [Inject]
        private void InjectDependencies(IWeaponTargetRegistry weaponTargetRegistry, IWatcherDamageRule watcherDamageRule,
                                        WatcherConfiguration watcherConfiguration) {
            _weaponTargetRegistry = weaponTargetRegistry;
            _watcherDamageRule = watcherDamageRule;
            _watcherConfiguration = watcherConfiguration;
        }

        public override void OnStartServer() {
            _health = _watcherConfiguration.Health;
            _weaponTargetRegistry.Register(TargetId, this);
        }

        public override void OnStopServer() =>
            _weaponTargetRegistry.Unregister(TargetId);

        public void ServerReceiveHit(in WeaponHit hit) =>
            ServerDamage(hit.Damage);

        [Server]
        public void ServerDamage(float damage) {
            if (IsAlive == false)
                return;

            _health = _watcherDamageRule.ApplyDamage(_health, damage);
            _hitCount++;
        }
    }
}
