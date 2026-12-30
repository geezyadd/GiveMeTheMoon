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
    // launches the ability's projectile at the place aimed at (AbilityAim), where it goes off.
    // What the player owns is what they bought (PlayerUpgrades),
    // so a rejoin has it back; the cooldowns start over. The player's own peer shows the launch at once, the server checks
    // it, launches the real projectile and tells every other peer.
    public sealed class PlayerAbilities : NetworkBehaviour {
        // Keeps these projectiles' ids apart from those of the weapon in the same player's hand (WeaponHolderSync).
        private const ulong ABILITY_PROJECTILE = 1UL << 63;

        [SerializeField] private PlayerUpgrades _upgrades;
        [SerializeField] private PlayerLifeBody _life;
        [SerializeField] private GrabController _grab;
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

        // The player's own peer: the ability in this slot that can be used now, null when there is none.
        public HandWeaponDefinition OwnerFindReady(int slot) {
            int ability = AbilitySlots.Find(HandWeapons, _upgrades.HandWeaponsBought, slot);
            return ability != AbilitySlots.NONE && _localAbilities.IsReady(ability, Time.timeAsDouble) ? HandWeapons[ability] : null;
        }

        // The player's own peer: what this ability takes round the place it goes off.
        public AbilityReach OwnerReachOf(HandWeaponDefinition ability) =>
            new(ability.ReachUpgrade != null ? _upgrades.ValueOf(ability.ReachUpgrade) : ability.ReachMeters,
                ability.ReachTakesEdges, ability.Weapon.Projectile.Explosion.Radius);

        public Color ColorOf(HandWeaponDefinition ability) =>
            _shopCatalog.NodeOfHandWeapon(ability)?.Accent ?? Color.white;

        // The player's own peer: throws the ability in this slot at the place aimed at, if it is ready.
        public void OwnerUse(int slot, AbilityAim aim) {
            if (OwnerFindReady(slot) == null)
                return;

            int ability = AbilitySlots.Find(HandWeapons, _upgrades.HandWeaponsBought, slot);
            _localAbilities.StartCooldown(ability, Time.timeAsDouble, CooldownOf(ability));
            ushort sequence = ++_sequence;
            Present(ability, aim.Origin, aim.Direction, aim.Distance, sequence);
            CmdUse(ability, aim.Origin, aim.Direction, aim.Distance, sequence);
        }

        [Command]
        private void CmdUse(int ability, Vector3 origin, Vector3 direction, float distance, ushort sequence) {
            if (CanUse(ability, origin, direction, distance) == false) {
                TargetRefuseUse(ability);
                return;
            }

            direction.Normalize();
            _serverCooldowns.Start(ability, NetworkTime.time, CooldownOf(ability));
            ProjectileDefinition projectile = HandWeapons[ability].Weapon.Projectile;
            ProjectileFlight flight = ProjectileFlight.To(projectile, distance, Time.fixedDeltaTime);
            CollectOwnColliders();
            _projectileSpawner.ServerSpawn(projectile, origin, direction * flight.Speed, ProjectileId(sequence), netId,
                _ownColliders.Colliders, ServerEndProjectile, flight.LifetimeSeconds);
            RpcUse(ability, origin, direction, distance, sequence);
        }

        private bool CanUse(int ability, Vector3 origin, Vector3 direction, float distance) =>
            AbilitySlots.IsOwned(HandWeapons, _upgrades.HandWeaponsBought, ability)
            && _life.LifeState == PlayerLifeState.Alive
            && _serverCooldowns.IsReady(ability, NetworkTime.time, _earlySeconds)
            && direction.sqrMagnitude > 0f
            && float.IsFinite(origin.x + origin.y + origin.z + direction.x + direction.y + direction.z + distance)
            && (origin - transform.position).sqrMagnitude <= _maxStartDistance * _maxStartDistance;

        [TargetRpc]
        private void TargetRefuseUse(int ability) =>
            _localAbilities.EndCooldown(ability);

        [ClientRpc(includeOwner = false)]
        private void RpcUse(int ability, Vector3 origin, Vector3 direction, float distance, ushort sequence) =>
            Present(ability, origin, direction, distance, sequence);

        // The launch as this peer sees it: its sound and, off the server, a copy of the projectile.
        private void Present(int ability, Vector3 origin, Vector3 direction, float distance, ushort sequence) {
            WeaponDefinition weapon = HandWeapons[ability].Weapon;
            CollectOwnColliders();
            WeaponShot shot = new(weapon.Id, origin, direction, weapon.RangeMeters, netId);
            _shotPresenter.Present(weapon, null, WeaponShotOutcome.CreateLaunch(shot, direction), ProjectileId(sequence),
                spawnsCopy: false, _ownColliders.Colliders);
            if (isServer)
                return;

            ProjectileFlight flight = ProjectileFlight.To(weapon.Projectile, distance, Time.fixedDeltaTime);
            _projectileSpawner.SpawnCopy(weapon.Projectile, origin, direction * flight.Speed, ProjectileId(sequence),
                _ownColliders.Colliders, flight.LifetimeSeconds);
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
            HandWeapons[ability].CooldownSecondsFor(_upgrades);

        private ulong ProjectileId(ushort sequence) =>
            ABILITY_PROJECTILE | ((ulong)netId << 16) | sequence;
    }
}
