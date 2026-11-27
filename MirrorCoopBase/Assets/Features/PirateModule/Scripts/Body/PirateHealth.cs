using System.Collections.Generic;
using Features.ExplosionModule.Contracts;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using Features.WeaponModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Body {
    // A pirate's health, on the server, synced to everyone. A weapon target (the server's hit path applies a player's
    // shot under this pirate's target id with the damage of the shooter's weapon; PirateWeaponTargetPart on its
    // colliders tells the shooter which id it struck), and an explosion receiver that takes the configured explosion
    // damage, less for a slower wave. What happens at 0 is the death step; for now the pirate only stops taking damage.
    public sealed class PirateHealth : NetworkBehaviour, IWeaponTarget, IExplosionReceiver {
        // Pirates keep to their own target id range, clear of the field rocks' and the debug targets' ids.
        private const ulong TARGET_ID_BASE = 0x9A7E000000000000UL;

        [SerializeField] private Transform _center;

        // Shown in the inspector so a tester can watch it go down.
        [SyncVar, SerializeField] private float _health;

        private IWeaponTargetRegistry _weaponTargetRegistry;
        private IExplosionReceiverRegistry _explosionReceiverRegistry;
        private IPirateDamageRule _damageRule;
        private PirateConfiguration _configuration;

        public ulong TargetId => TARGET_ID_BASE + netId;
        public float Health => _health;
        public bool IsAlive => _health > 0f;

        public Vector3 Center => _center != null ? _center.position : transform.position;
        // The ragdoll's parts are PlayerExplosionReaction's; this receiver only counts damage.
        public IReadOnlyList<Rigidbody> Parts => System.Array.Empty<Rigidbody>();

        [Inject]
        private void InjectDependencies(
            IWeaponTargetRegistry weaponTargetRegistry,
            IExplosionReceiverRegistry explosionReceiverRegistry,
            IPirateDamageRule damageRule,
            PirateConfiguration configuration) {
            _weaponTargetRegistry = weaponTargetRegistry;
            _explosionReceiverRegistry = explosionReceiverRegistry;
            _damageRule = damageRule;
            _configuration = configuration;
        }

        public override void OnStartServer() {
            _health = _configuration.Health;
            _weaponTargetRegistry.Register(TargetId, this);
            _explosionReceiverRegistry.Add(this);
        }

        public override void OnStopServer() {
            _weaponTargetRegistry.Unregister(TargetId);
            _explosionReceiverRegistry.Remove(this);
        }

        public void ServerReceiveHit(in WeaponHit hit) =>
            _health = _damageRule.ApplyDamage(_health, hit.Damage);

        // The wave runs on every peer; only the server counts the damage.
        public void ReceiveExplosion(ExplosionHit hit) {
            if (isServer == false)
                return;

            float damage = _damageRule.ExplosionDamage(hit.Speed, _configuration.ExplosionFullDamageSpeed, _configuration.ExplosionDamage);
            _health = _damageRule.ApplyDamage(_health, damage);
        }
    }
}
