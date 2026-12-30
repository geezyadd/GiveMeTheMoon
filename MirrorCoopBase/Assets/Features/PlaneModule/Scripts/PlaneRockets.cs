using Features.AudioModule;
using Features.DiveModule;
using Features.DiveModule.FarRocks;
using Features.ExplosionModule;
using Features.ExplosionModule.Configuration;
using Features.NetworkModelModule.Scripts;
using Features.UpgradeModule;
using Features.WeaponModule.Scripts.Projectiles;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule {
    // The rockets of a player's plane on the network. They fly beside the machine gun, which is the weapon the pilot holds,
    // so they have a path of their own: the pilot's peer launches a copy at once and tells the server, the server launches
    // the real rocket and tells the others. Where the real one goes off, the server damages the rocks.
    public sealed class PlaneRockets : NetworkBehaviour {
        // Above every id of WeaponHolderSync's projectiles (net id and shot number).
        private const ulong ID_BASE = 1UL << 63;
        // Rockets come in bunches after a hitch, so the server lets them be this much closer together.
        private const float SERVER_INTERVAL_SHARE = 0.5f;

        [SerializeField] private PlayerPlane _plane;

        private PlaneRocketSettings _settings;
        private PlayerUpgrades _upgrades;
        private IProjectileSpawner _spawner;
        private IExplosionService _explosions;
        private IPlayerIdentityService _identities;
        private IAudioService _audio;
        private PlaneRocketBlast _blast;
        private ushort _shot;
        private float _nextShotTime;
        private double _serverNextShotTime;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration, IProjectileSpawner spawner, IExplosionService explosions,
            IPlayerIdentityService identities, IAudioService audio, DiveRockRegistry rocks, DiveFarRockWaker farRocks) {
            _settings = configuration.Rockets;
            _spawner = spawner;
            _explosions = explosions;
            _identities = identities;
            _audio = audio;
            _blast = new PlaneRocketBlast(rocks, farRocks);
        }

        private void Awake() =>
            _upgrades = GetComponent<PlayerUpgrades>();

        public override void OnStartServer() =>
            _explosions.ServerExploded += OnServerExploded;

        public override void OnStopServer() =>
            _explosions.ServerExploded -= OnServerExploded;

        // The pilot holds the button: a rocket whenever the last one is long enough ago and the next one is loaded.
        public void OwnerFire() {
            PlaneArms arms = _plane.Arms;
            if (arms == null || arms.RocketRack.IsLoaded((ushort)(_shot + 1)) == false || Time.time < _nextShotTime)
                return;

            _nextShotTime = Time.time + _settings.SecondsBetweenShots;
            _shot++;
            Vector3 origin = arms.RocketRack.GetOrigin(_shot);
            Vector3 direction = arms.DirectionFrom(origin);
            if (isServer == false)
                ShowLaunch(origin, direction, _shot);

            CmdLaunch(origin, direction, _shot);
        }

        [Command]
        private void CmdLaunch(Vector3 origin, Vector3 direction, ushort shot) {
            if (_plane.Arms == null || _plane.Arms.RocketRack.HasRockets == false || direction.sqrMagnitude < 0.5f || NetworkTime.time < _serverNextShotTime)
                return;

            _serverNextShotTime = NetworkTime.time + _settings.SecondsBetweenShots * SERVER_INTERVAL_SHARE;
            _spawner.ServerSpawn(_settings.Projectile, origin, direction.normalized * _settings.Projectile.Speed, IdOf(shot), netId,
                _plane.Arms.Colliders, ServerEnd);
            if (isClient)
                PresentLaunch(origin, shot);

            RpcLaunch(origin, direction, shot);
        }

        [ClientRpc(includeOwner = false)]
        private void RpcLaunch(Vector3 origin, Vector3 direction, ushort shot) {
            if (isServer == false)
                ShowLaunch(origin, direction, shot);
        }

        private void ShowLaunch(Vector3 origin, Vector3 direction, ushort shot) {
            _spawner.SpawnCopy(_settings.Projectile, origin, direction.normalized * _settings.Projectile.Speed, IdOf(shot),
                _plane.Arms != null ? _plane.Arms.Colliders : null);
            PresentLaunch(origin, shot);
        }

        private void PresentLaunch(Vector3 origin, ushort shot) {
            _audio.PlayOneShot(_settings.LaunchSound, origin);
            if (_plane.Arms != null)
                _plane.Arms.RocketRack.Launch(shot);
        }

        // The pilot may have left the game by the time the rocket goes off.
        private void ServerEnd(ulong id) {
            if (this != null && NetworkServer.active)
                RpcEnd(id);
        }

        [ClientRpc]
        private void RpcEnd(ulong id) {
            if (isServer == false)
                _spawner.EndCopy(id);
        }

        private void OnServerExploded(Vector3 center, ExplosionPreset preset, uint ownerNetId) {
            if (ownerNetId == netId && _settings.Projectile.Explosion.IsSameAs(preset))
                _blast.ServerDamageRocks(center, _upgrades.ValueOf(_settings.DamageUpgrade), _settings.RockRadius,
                    connectionToClient != null ? _identities.GetKey(connectionToClient) : default);
        }

        private ulong IdOf(ushort shot) =>
            ID_BASE | ((ulong)netId << 16) | shot;
    }
}
