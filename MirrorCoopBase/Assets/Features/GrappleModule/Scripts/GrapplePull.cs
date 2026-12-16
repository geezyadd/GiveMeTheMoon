using Features.BackpackModule;
using Features.CharacterMovableModule.Scripts.Body;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Each physics step the stretched rope pulls both ends toward each other, each on the peer that simulates it: the
    // player's body on its owner's peer, a loose rigidbody it is hooked to on the server. Another player or anything
    // without a rigidbody is a fixed point: only the puller moves. The server lets go of a rope whose target is gone.
    // The player's backpack makes the pull harder (its level's pull multiplier), on both ends.
    public sealed class GrapplePull : MonoBehaviour {
        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerBackpack _backpack;

        private GrappleRope _rope;
        private GrappleConfiguration _configuration;
        private GrappleAnchor _lastAnchor;
        private float _lastDistance;

        [Inject]
        private void InjectDependencies(GrappleRope rope, GrappleConfiguration configuration) {
            _rope = rope;
            _configuration = configuration;
        }

        private void FixedUpdate() {
            GrappleAnchor anchor = _grapple.Anchor;
            if (_grapple.TryGetAnchorPoint(out Vector3 anchorPoint, out NetworkIdentity target) == false) {
                if (anchor.IsHooked && _grapple.isServer)
                    _grapple.ServerRelease();

                _lastAnchor = GrappleAnchor.None;
                return;
            }

            if (_grapple.isServer)
                SlowTargetTurn(FindLooseBody(target));

            // Feet planted on the rock: the plant's hold keeps the body there (GrapplePlantHold), the rope does not pull.
            if (anchor.IsPlanted) {
                _lastAnchor = GrappleAnchor.None;
                return;
            }

            Vector3 origin = _grapple.Origin;
            Vector3 toAnchor = anchorPoint - origin;
            float distance = toAnchor.magnitude;
            float stretchSpeed = anchor.Equals(_lastAnchor) ? (distance - _lastDistance) / Time.fixedDeltaTime : 0f;
            _lastAnchor = anchor;
            _lastDistance = distance;
            if (distance <= Mathf.Epsilon)
                return;

            IMovableBody body = _grapple.Body;
            Rigidbody targetBody = FindLooseBody(target);
            float reducedMass = GrappleRope.ReducedMass(body.Mass, targetBody != null ? targetBody.mass : 0f);
            float length = _rope.LengthAfter(anchor.Length, NetworkTime.time - anchor.HookTime);
            float tension = _rope.Tension(distance, stretchSpeed, length, reducedMass) * PullMultiplier();
            if (tension <= 0f)
                return;

            Vector3 direction = toAnchor / distance;
            if (_grapple.isOwned && body.IsKinematic == false)
                body.AddAcceleration(direction * (tension / body.Mass));

            if (_grapple.isServer && targetBody != null && targetBody.isKinematic == false)
                PullTarget(targetBody, -direction * tension, anchorPoint);
        }

        // The whole pull moves the rock, but only a share of the turn it would give at the hook point spins it, so a
        // hooked rock does not start spinning hard.
        private void PullTarget(Rigidbody targetBody, Vector3 force, Vector3 point) {
            targetBody.AddForce(force, ForceMode.Force);
            Vector3 lever = point - targetBody.worldCenterOfMass;
            targetBody.AddTorque(Vector3.Cross(lever, force) * _configuration.TargetTurnShare, ForceMode.Force);
        }

        // A hooked rock never turns faster than the configured speed, whatever spins it (the rope, the player bumping
        // into it on arrival, standing on it).
        private void SlowTargetTurn(Rigidbody targetBody) {
            if (targetBody == null || targetBody.isKinematic)
                return;

            float maxTurn = _configuration.TargetMaxTurnDegreesPerSecond * Mathf.Deg2Rad;
            Vector3 spin = targetBody.angularVelocity;
            if (spin.sqrMagnitude > maxTurn * maxTurn)
                targetBody.angularVelocity = spin.normalized * maxTurn;
        }

        private float PullMultiplier() =>
            _backpack != null ? _backpack.PullMultiplier : 1f;

        // A rigidbody the rope can move: not a player (its owner simulates it).
        private static Rigidbody FindLooseBody(NetworkIdentity target) {
            if (target == null || target.TryGetComponent(out PlayerGrapple _))
                return null;

            return target.TryGetComponent(out Rigidbody body) ? body : null;
        }
    }
}
