using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.HandWeaponModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;
using Features.WeaponModule.Scripts.Definitions;
using Features.WeaponModule.Scripts.Impacts;
using Features.WeaponModule.Scripts.Network;
using Features.WeaponModule.Scripts.Parts.Delivery;
using Features.WeaponModule.Scripts.Projectiles;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.AbilityModule {
    // A player's abilities on the network: the binding bomb, the black hole, the roped hole. Nothing is held: a use
    // launches the ability's projectile at once along the view. What the player owns is what they bought (PlayerUpgrades),
    // so a rejoin has it back; the cooldowns start over. The player's own peer shows the launch at once, the server checks
    // it, launches the real projectile and tells every other peer.
    public sealed class PlayerAbilities : NetworkBehaviour {
        // Keeps these projectiles' ids apart from those of the weapon in the same player's hand (WeaponHolderSync).
        private const ulong ABILITY_PROJECTILE = 1UL << 63;

        [SerializeField] private PlayerUpgrades _upgrades;
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private GrabController _grab;
        [Tooltip("The projectile starts this far ahead of the body along the view, metres.")]
        [SerializeField, Min(0f)] private float _startAheadMeters = 0.6f;
        [Tooltip("The server refuses a use that starts farther than this from where it sees the body, metres.")]
        [SerializeField, Min(0f)] private float _maxStartDistance = 8f;
        [Tooltip("The server takes a use this much before the cooldown is over, seconds: messages do not arrive evenly.")]
        [SerializeField, Min(0f)] private float _earlySeconds = 0.3f;

        private readonly WeaponHolderColliders _ownColliders = new();
        private readonly AbilityCooldowns _serverCooldowns = new();

        private ShopCatalog _shopCatalog;
        private LocalAbilitiesModel _localAbilities;
        private WeaponShotPresenter _shotPresenter;
        private IProjectileSpawner _projectileSpawner;
        private IWeaponImpactLookup _impactLookup;
        private ushort _sequence;

        private IReadOnlyList<HandWeaponDefinition> HandWeapons => _shopCatalog.HandWeapons;

        [Inject]
        private void InjectDependencies(
            ShopCatalog shopCatalog,
            LocalAbilitiesModel localAbilities,
            WeaponShotPresenter shotPresenter,
            IProjectileSpawner projectileSpawner,
            IWeaponImpactLookup impactLookup) {
            _shopCatalog = shopCatalog;
            _localAbilities = localAbilities;
            _shotPresenter = shotPresenter;
            _projectileSpawner = projectileSpawner;
            _impactLookup = impactLookup;
        }

        public override void OnStartLocalPlayer() =>
            _localAbilities.Reset();

        // The player's own peer: uses the ability in this slot, if there is one and it is ready.
        public void OwnerUse(int slot, Transform view) {
            int ability = AbilitySlots.Find(HandWeapons, _upgrades.HandWeaponsBought, slot);
            double now = Time.timeAsDouble;
            if (ability == AbilitySlots.NONE || _localAbilities.IsReady(ability, now) == false)
                return;

            // On the view's centre line, level with the body: it flies where the crosshair points.
            float along = Mathf.Max(Vector3.Dot(transform.position - view.position, view.forward), 0f) + _startAheadMeters;
            Vector3 origin = view.position + view.forward * along;
            _localAbilities.StartCooldown(ability, now, CooldownOf(ability));
            ushort sequence = ++_sequence;
            Present(ability, origin, view.forward, sequence);
            CmdUse(ability, origin, view.forward, sequence);
        }

        [Command]
        private void CmdUse(int ability, Vector3 origin, Vector3 direction, ushort sequence) {
            if (CanUse(ability, origin, direction) == false) {
                TargetRefuseUse(ability);
                return;
            }

            direction.Normalize();
            _serverCooldowns.Start(ability, NetworkTime.time, CooldownOf(ability));
            ProjectileDefinition projectile = HandWeapons[ability].Weapon.Projectile;
            CollectOwnColliders();
            _projectileSpawner.ServerSpawn(projectile, origin, direction * projectile.Speed, ProjectileId(sequence), netId,
                _ownColliders.Colliders, ServerEndProjectile);
            RpcUse(ability, origin, direction, sequence);
        }

        private bool CanUse(int ability, Vector3 origin, Vector3 direction) =>
            AbilitySlots.IsOwned(HandWeapons, _upgrades.HandWeaponsBought, ability)
            && _life.LifeState == PlayerLifeState.Alive
            && _serverCooldowns.IsReady(ability, NetworkTime.time, _earlySeconds)
            && direction.sqrMagnitude > 0f
            && (origin - transform.position).sqrMagnitude <= _maxStartDistance * _maxStartDistance;

        [TargetRpc]
        private void TargetRefuseUse(int ability) =>
            _localAbilities.EndCooldown(ability);

        [ClientRpc(includeOwner = false)]
        private void RpcUse(int ability, Vector3 origin, Vector3 direction, ushort sequence) =>
            Present(ability, origin, direction, sequence);

        // The launch as this peer sees it: its sound and, off the server, a copy of the projectile.
        private void Present(int ability, Vector3 origin, Vector3 direction, ushort sequence) {
            WeaponDefinition weapon = HandWeapons[ability].Weapon;
            CollectOwnColliders();
            WeaponShot shot = new(weapon.Id, origin, direction, weapon.RangeMeters, netId);
            _shotPresenter.Present(weapon, null, WeaponShotOutcome.CreateLaunch(shot, direction), ProjectileId(sequence),
                spawnsCopy: isServer == false, _ownColliders.Colliders);
        }

        // The player may be gone by the time the projectile goes off.
        private void ServerEndProjectile(ulong projectileId) {
            if (this != null && NetworkServer.active)
                RpcProjectileEnded(projectileId);
        }

        [ClientRpc]
        private void RpcProjectileEnded(ulong projectileId) {
            if (isServer == false)
                _projectileSpawner.EndCopy(projectileId);
        }

        private void CollectOwnColliders() =>
            _ownColliders.Collect(_impactLookup, netId, _grab.Held);

        private float CooldownOf(int ability) =>
            HandWeapons[ability].CooldownSeconds;

        private ulong ProjectileId(ushort sequence) =>
            ABILITY_PROJECTILE | ((ulong)netId << 16) | sequence;
    }
}
