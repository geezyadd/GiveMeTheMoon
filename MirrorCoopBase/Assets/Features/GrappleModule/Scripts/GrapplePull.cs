using Features.BackpackModule;
using Features.CharacterMovableModule.Scripts.Body;
using Features.DiveModule;
using Features.DiveModule.Rest;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // Each physics step the stretched rope pulls both ends toward each other, each on the peer that simulates it: the
    // player's body on its owner's peer, a loose rigidbody it is hooked to on the server. Another player or anything
    // without a rigidbody is a fixed point: only the puller moves. The server lets go of a rope whose target is gone.
    // The player's backpack makes the pull harder, on both ends; the player's rope upgrade reels in faster.
    public sealed class GrapplePull : MonoBehaviour {
        // How long a rock the rope takes hold of stays awake at least; the hold keeps it so after that.
        private const float HOOKED_AWAKE_SECONDS = 1f;

        [SerializeField] private PlayerGrapple _grapple;
        [SerializeField] private PlayerBackpack _backpack;
        [SerializeField] private GrappleFloorLanding _floorLanding;
        [SerializeField] private GrappleVault _vault;

        private GrappleRope _rope;
        private GrappleConfiguration _configuration;
        private GrappleAnchor _lastAnchor;
        private Vector3 _lastAnchorPoint;
        private Rigidbody _cappedBody;
        private float _cappedBodyMaxTurn;
        // The hook that held a RopeHandle.
        private GrappleAnchor _handleAnchor;

        [Inject]
        private void InjectDependencies(GrappleRope rope, GrappleConfiguration configuration) {
            _rope = rope;
            _configuration = configuration;
        }

        private void OnDisable() =>
            CapTurn(null);

        private void FixedUpdate() {
            GrappleAnchor anchor = _grapple.Anchor;
            if (_grapple.TryGetAnchorPoint(out Vector3 anchorPoint, out NetworkIdentity target) == false) {
                if (anchor.IsHooked && _grapple.isServer)
                    _grapple.ServerRelease("target_gone");

                CapTurn(null);
                _lastAnchor = GrappleAnchor.None;
                return;
            }

            if (HasLostHandle(anchor, target)) {
                if (_grapple.isServer)
                    _grapple.ServerRelease("handle_gone");
                else if (_grapple.isOwned)
                    _grapple.LetGo();

                // The point it held is gone too: not one more step of the pull.
                CapTurn(null);
                _lastAnchor = GrappleAnchor.None;
                return;
            }

            if (_grapple.isServer)
                CapTurn(FindLooseBody(target));

            // Feet planted on the rock: the plant's hold keeps the body there (GrapplePlantHold), the rope does not pull;
            // nor does it while the player still hops off a floor or flies over a platform's edge (GrappleVault).
            if (anchor.IsPlanted || _grapple.IsPulling == false || _vault.IsVaulting) {
                _lastAnchor = GrappleAnchor.None;
                return;
            }

            if (_grapple.isOwned)
                anchorPoint = _floorLanding.PullPoint(anchorPoint);

            Vector3 origin = _grapple.Origin;
            Vector3 toAnchor = anchorPoint - origin;
            float distance = toAnchor.magnitude;
            Vector3 anchorVelocity = anchor.Equals(_lastAnchor)
                ? (anchorPoint - _lastAnchorPoint) / Time.fixedDeltaTime
                : Vector3.zero;
            _lastAnchor = anchor;
            _lastAnchorPoint = anchorPoint;
            if (distance <= Mathf.Epsilon)
                return;

            if (_grapple.isOwned && PlayerGrapple.TryGetHandle(target, out RopeHandle handle)
                && distance > _grapple.RopeLength + handle.TearStretch) {
                _grapple.LetGo();
                return;
            }

            IMovableBody body = _grapple.Body;
            // How fast the rope stretches: the hook point's own move against the whole body's speed along the rope.
            // Not the change of the distance from the rope's origin: the origin rides the hips, which sway with every
            // limb, and that sway shook the rope's damping.
            float stretchSpeed = Vector3.Dot(anchorVelocity - body.Velocity, toAnchor / distance);
            Rigidbody targetBody = FindLooseBody(target);
            float reducedMass = GrappleRope.ReducedMass(body.Mass, targetBody != null ? targetBody.mass : 0f);
            float tension = _rope.Tension(distance, stretchSpeed, _grapple.RopeLength, reducedMass) * PullMultiplier();
            if (tension <= 0f)
                return;

            Vector3 direction = toAnchor / distance;
            if (_grapple.isOwned && body.IsKinematic == false) {
                body.AddAcceleration(direction * (tension / body.Mass));
                _grapple.ReportPull();
            }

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
        // While hooked the target's spin stays under Target Max Turn Degrees Per Second: the rigidbody's own limit, which
        // the physics keeps inside its step (a clamp before the step let a body pressed on the rock spin it at 8 deg/s
        // against a 2 deg/s cap), put back as it was when the rope leaves it. Server only (null lets go of the cap).
        private void CapTurn(Rigidbody targetBody) {
            if (targetBody != null && targetBody.isKinematic)
                targetBody = null;

            if (targetBody != _cappedBody) {
                if (_cappedBody != null) {
                    _cappedBody.maxAngularVelocity = _cappedBodyMaxTurn;
                    if (_cappedBody.TryGetComponent(out DiveAsteroid oldRock))
                        oldRock.ServerReleaseSpin();
                }

                _cappedBody = targetBody;
                if (targetBody != null) {
                    _cappedBodyMaxTurn = targetBody.maxAngularVelocity;
                    if (targetBody.TryGetComponent(out DiveAsteroid rock))
                        rock.ServerHoldSpin();
                    // It may rest: the clients must see it move from the first pull.
                    if (targetBody.TryGetComponent(out DiveRockRest rest))
                        rest.ServerKeepAwake(HOOKED_AWAKE_SECONDS);
                }
            }

            if (targetBody == null)
                return;

            float maxTurn = _configuration.TargetMaxTurnDegreesPerSecond * Mathf.Deg2Rad;
            targetBody.maxAngularVelocity = maxTurn;
            Vector3 spin = targetBody.angularVelocity;
            if (spin.sqrMagnitude > maxTurn * maxTurn)
                targetBody.angularVelocity = spin.normalized * maxTurn;
        }

        // What the rope held is gone from under its rider: the rope would jump to the rider's own body.
        private bool HasLostHandle(GrappleAnchor anchor, NetworkIdentity target) {
            if (PlayerGrapple.TryGetHandle(target, out _)) {
                _handleAnchor = anchor;
                return false;
            }

            return _handleAnchor.IsSameHook(anchor);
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
