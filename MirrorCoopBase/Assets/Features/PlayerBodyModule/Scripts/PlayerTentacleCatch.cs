using System.Collections.Generic;
using Features.ActiveRagdollModule;
using Features.CharacterMovableModule.Scripts;
using Features.GrabModule.Scripts;
using Features.TentacleModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlayerBodyModule {
    // A player as a body a grabber tentacle catches, on every peer. Every peer's tentacle reaches for it and holds it;
    // only the peer that simulates the real body (its owner, or the server for a body nobody owns) moves it: limp while
    // held, its root limb pulled onto the tentacle's tip and carried along with it, then thrown or dropped. The other
    // peers see that through the body's own sync. A seated player is not caught. Caught, everything they carry drops
    // (the server's copy of the catch, as on death).
    public sealed class PlayerTentacleCatch : MonoBehaviour, ITentacleCatchable {
        [SerializeField] private RagdollBody _ragdoll;
        [SerializeField] private RagdollKnockdown _knockdown;
        [SerializeField] private CharacterMovableBase _movable;
        [Tooltip("The player's hand: caught, it drops everything the player carries (on the server).")]
        [SerializeField] private GrabController _grab;
        [Tooltip("While held the body stays limp; every step renews this much limp time, s.")]
        [SerializeField, Min(0.05f)] private float _heldLimpSeconds = 0.5f;
        [Tooltip("Thrown or dropped, it stays limp this long before it gets up, s.")]
        [SerializeField, Min(0f)] private float _releasedLimpSeconds = 1.2f;
        [Tooltip("The pull of the root limb onto the tip while held: velocity per metre off it.")]
        [SerializeField, Min(0f)] private float _holdPull = 50f;
        [Tooltip("The fastest the pull moves the root limb toward the tip, m/s, on top of the tip's own velocity.")]
        [SerializeField, Min(0f)] private float _maxHoldPullSpeed = 80f;

        private readonly List<Rigidbody> _parts = new();
        private ITentacleCatchableRegistry _registry;
        private bool _isCaught;

        public IReadOnlyList<Rigidbody> Parts => _parts;

        public Vector3 GripPoint => _ragdoll != null && _ragdoll.Root != null
            ? _ragdoll.Root.Rigidbody.position
            : transform.position;

        public Vector3 GripVelocity => _ragdoll != null && _ragdoll.Root != null && !_ragdoll.Root.Rigidbody.isKinematic
            ? _ragdoll.Root.Rigidbody.linearVelocity
            : Vector3.zero;

        public bool CanBeCaught => isActiveAndEnabled && !_isCaught && !_movable.IsHeld && _ragdoll != null && _ragdoll.Root != null;

        [Inject]
        private void Construct(ITentacleCatchableRegistry registry) {
            _registry = registry;
            if (isActiveAndEnabled)
                _registry.Add(this);
        }

        private void Awake() {
            if (_ragdoll == null)
                return;

            foreach (RagdollLimb limb in _ragdoll.Limbs)
                _parts.Add(limb.Rigidbody);
        }

        private void OnEnable() =>
            _registry?.Add(this);

        private void OnDisable() {
            _registry?.Remove(this);
            _isCaught = false;
        }

        public void Catch() {
            _isCaught = true;
            if (NetworkServer.active && _grab != null)
                _grab.ServerDropEverything();

            if (SimulatesHere)
                _knockdown.KnockDown(_heldLimpSeconds);
        }

        public void HoldAt(Vector3 point, Vector3 velocity) {
            if (!_isCaught || !SimulatesHere)
                return;

            _knockdown.KnockDown(_heldLimpSeconds);
            Rigidbody root = _ragdoll.Root.Rigidbody;
            Vector3 pull = Vector3.ClampMagnitude((point - root.position) * _holdPull, _maxHoldPullSpeed);
            root.linearVelocity = velocity + pull;
        }

        public void Throw(Vector3 velocity) {
            if (!_isCaught)
                return;

            _isCaught = false;
            if (!SimulatesHere)
                return;

            _knockdown.KnockDown(_releasedLimpSeconds);
            foreach (Rigidbody part in _parts)
                part.linearVelocity = velocity;
        }

        public void Free() {
            if (!_isCaught)
                return;

            _isCaught = false;
            if (SimulatesHere)
                _knockdown.KnockDown(_releasedLimpSeconds);
        }

        // The real body on this peer, awake: a copy or a sleeping ragdoll is left to the body's own sync.
        private bool SimulatesHere =>
            _ragdoll != null && _ragdoll.Root != null && _knockdown != null && _movable.SimulatesSelf && !_ragdoll.Root.Rigidbody.isKinematic;
    }
}
