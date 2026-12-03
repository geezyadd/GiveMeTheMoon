using System;
using System.Collections.Generic;
using Features.ExplosionModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.TelescopeModule.Network {
    // On the server, an explosion strong enough to knock the observer down frees the telescope, so the knockdown can
    // throw their body (PlayerBodyModule's reaction waits for the seat to let go), as with a ship's seat. A locked
    // observer (a point's riddle) stays seated: the hit waits for the seat until it is dropped.
    public sealed class TelescopeExplosionEject : MonoBehaviour, IExplosionReceiver {
        [SerializeField] private Telescope _telescope;

        private IExplosionReceiverRegistry _registry;

        public Vector3 Center => _telescope.ObserverPosition;
        public IReadOnlyList<Rigidbody> Parts => Array.Empty<Rigidbody>();

        [Inject]
        private void InjectDependencies(IExplosionReceiverRegistry registry) {
            _registry = registry;
            if (isActiveAndEnabled)
                _registry.Add(this);
        }

        private void OnEnable() =>
            _registry?.Add(this);

        private void OnDisable() =>
            _registry?.Remove(this);

        public void ReceiveExplosion(ExplosionHit hit) {
            if (NetworkServer.active && hit.KnocksDown && _telescope.IsLocked == false)
                _telescope.ServerFree();
        }
    }
}
