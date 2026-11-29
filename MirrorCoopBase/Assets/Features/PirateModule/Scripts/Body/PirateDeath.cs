using Features.ActiveRagdollModule;
using Features.PirateModule.Configuration;
using Features.PirateModule.Core;
using Features.PirateModule.Island;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Body {
    // A pirate with no health left. On every peer (a late joiner too): the ragdoll goes limp for good (a knockdown
    // longer than the corpse lies) and the health bar hides. On the server: the weapon drops loose, the corpse lies for the configured time,
    // then the pirate is removed and its island gets a new one later (IPirateRespawnQueue).
    public sealed class PirateDeath : NetworkBehaviour {
        // The limp time is longer than the corpse lies, so it never gets up before it is removed.
        private const float LIMP_EXTRA_SECONDS = 5f;

        [SerializeField] private PirateHealth _health;
        [SerializeField] private RagdollKnockdown _knockdown;
        [SerializeField] private GameObject _healthBar;
        [SerializeField] private PirateWeaponHand _weaponHand;

        private PirateConfiguration _configuration;
        private IPirateRespawnQueue _respawnQueue;
        private PirateIsland _island;
        private bool _isShownDead;
        private float _removeAt;
        private bool _isRemoved;

        [Inject]
        private void InjectDependencies(PirateConfiguration configuration, IPirateRespawnQueue respawnQueue) {
            _configuration = configuration;
            _respawnQueue = respawnQueue;
        }

        [Server]
        public void ServerSetIsland(PirateIsland island) =>
            _island = island;

        private void Update() {
            if (_health.IsAlive || _configuration == null)
                return;

            if (_isShownDead == false)
                ShowDead();

            if (isServer && _isRemoved == false && Time.time >= _removeAt)
                ServerRemove();
        }

        private void ShowDead() {
            _isShownDead = true;
            _removeAt = Time.time + _configuration.CorpseSeconds;
            _knockdown.KnockDown(_configuration.CorpseSeconds + LIMP_EXTRA_SECONDS);
            if (_healthBar != null)
                _healthBar.SetActive(false);
            if (isServer && _weaponHand != null)
                _weaponHand.ServerDrop();
        }

        private void ServerRemove() {
            _isRemoved = true;
            if (_island != null)
                _respawnQueue.ServerSchedule(_island);
            NetworkServer.Destroy(gameObject);
        }
    }
}
