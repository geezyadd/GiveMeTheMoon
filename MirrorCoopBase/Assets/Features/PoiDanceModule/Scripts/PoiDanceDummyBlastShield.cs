using System.Collections.Generic;
using Features.ActiveRagdollModule;
using Features.ExplosionModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.PoiDanceModule {
    // Every peer: claims the dummy's limbs from the explosions, so the fail blasts next to the podium leave it dancing.
    // Unclaimed, its limbs would be loose rigidbodies, which a wave throws only on the server: the host's dummy alone
    // would be blown off the podium while every client's kept dancing (the dummy is local, nothing syncs it).
    // The wave hands the claimed limbs to this receiver, and it does nothing with them.
    public sealed class PoiDanceDummyBlastShield : MonoBehaviour, IExplosionReceiver {
        [SerializeField] private RagdollBody _body;

        private readonly List<Rigidbody> _parts = new();
        private IExplosionReceiverRegistry _explosionReceiverRegistry;

        public Vector3 Center =>
            _body.Root.Rigidbody.position;

        public IReadOnlyList<Rigidbody> Parts =>
            _parts;

        // Injected before or after OnEnable (a scene object or an instantiated platform): it joins the registry then.
        [Inject]
        private void InjectDependencies(IExplosionReceiverRegistry explosionReceiverRegistry) {
            _explosionReceiverRegistry = explosionReceiverRegistry;
            if (isActiveAndEnabled)
                Join();
        }

        private void OnEnable() {
            if (_explosionReceiverRegistry != null)
                Join();
        }

        private void OnDisable() =>
            _explosionReceiverRegistry?.Remove(this);

        // The registry reads the parts when a receiver joins, which may come before this object's Awake.
        private void Join() {
            if (_parts.Count == 0)
                foreach (RagdollLimb limb in _body.Limbs)
                    _parts.Add(limb.Rigidbody);
            _explosionReceiverRegistry.Add(this);
        }

        // The dummy is a prop: a blast does not move it.
        public void ReceiveExplosion(ExplosionHit hit) {
        }
    }
}
