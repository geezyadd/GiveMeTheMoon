using System;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.FloatingControllerModule;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.GrabModule.Scripts {
    // Finds what the camera looks at within the player's reach. The ray goes along the camera view but starts level
    // with the player's eye, so the third-person camera behind the player does not eat the reach.
    // Call it after the camera has moved. What carries the player (the flying ship) is drawn between its physics steps,
    // a little behind its colliders, so its colliders are looked for by the same ray moved from the drawn carrier to its
    // physics pose. Everything else (the still world, the items pinned on the deck at its drawn pose) is where it is
    // drawn and is looked for by the ray as it is.
    public sealed class InteractionAim {
        private const int MAX_HITS = 16;

        private readonly IGameCameraService _cameras;
        private readonly GrabConfiguration _configuration;
        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];

        private Collider _cachedCollider;
        private Grabbable _cachedGrabbable;
        private InteractableBase[] _cachedInteractables = Array.Empty<InteractableBase>();
        private Transform _cachedPlayer;
        private CharacterMovableBase _cachedMovable;
        private ICarrier _cachedCarrier;
        private Rigidbody _cachedCarrierBody;
        private float _nearestBlocker;
        private float _nearestTarget;
        private Collider _solidTarget;
        private float _nearestSolid;
        private float _lastHitTime = float.NegativeInfinity;

        // What the last successful TryGetLookedAt found.
        public Collider LookedAtCollider => _cachedCollider;

        public InteractionAim(IGameCameraService cameras, GrabConfiguration configuration) {
            _cameras = cameras;
            _configuration = configuration;
        }

        public bool TryGetLookedAt(Transform player, Vector3 eye, out Grabbable grabbable, out InteractableBase[] interactables) {
            grabbable = null;
            interactables = Array.Empty<InteractableBase>();
            if (TryFindTargetCollider(player, eye, out Collider target) == false)
                return TryHoldLastTarget(out grabbable, out interactables);

            _lastHitTime = Time.unscaledTime;

            if (target != _cachedCollider) {
                _cachedCollider = target;
                _cachedGrabbable = target.GetComponentInParent<Grabbable>();
                _cachedInteractables = target.GetComponentsInParent<InteractableBase>(true);
            }

            grabbable = _cachedGrabbable;
            interactables = _cachedInteractables;
            return true;
        }

        // A ray that slipped off the target it was on a moment ago keeps it for the hold time, so one frame's miss does
        // not make the outline flicker. A target that is gone or switched off is not held.
        private bool TryHoldLastTarget(out Grabbable grabbable, out InteractableBase[] interactables) {
            grabbable = null;
            interactables = Array.Empty<InteractableBase>();
            if (_cachedCollider == null || _cachedCollider.enabled == false || _cachedCollider.gameObject.activeInHierarchy == false)
                return false;

            if (Time.unscaledTime - _lastHitTime > _configuration.AimHoldSeconds)
                return false;

            grabbable = _cachedGrabbable;
            interactables = _cachedInteractables;
            return true;
        }

        private bool TryFindTargetCollider(Transform player, Vector3 eye, out Collider target) {
            target = null;
            Camera camera = _cameras.OutputCamera;
            if (camera == null)
                return false;

            Transform view = camera.transform;
            Vector3 direction = view.forward;
            float behindEye = Mathf.Max(0f, Vector3.Dot(eye - view.position, direction));
            Ray ray = new(view.position + direction * behindEye, direction);
            _nearestBlocker = float.MaxValue;
            _nearestTarget = float.MaxValue;
            _solidTarget = null;
            _nearestSolid = float.MaxValue;
            Rigidbody carrier = FindCarrierBody(player);
            Cast(player, ray, carrier, false, ref target);
            if (carrier != null)
                Cast(player, MoveToPhysicsPose(ray, carrier), carrier, true, ref target);

            // A zone to use (a shop's counter) does not hide an item that lies in it or a solid thing to use on it.
            if (target != null && target.isTrigger && _solidTarget != null && _nearestSolid <= _nearestBlocker) {
                target = _solidTarget;
                return true;
            }

            return target != null && _nearestTarget <= _nearestBlocker;
        }

        // The nearest target and blocker among the carrier's colliders only, or among all the others.
        private void Cast(Transform player, Ray ray, Rigidbody carrier, bool isForCarrier, ref Collider target) {
            int interactableMask = _configuration.InteractableMask;
            int blockerMask = _configuration.AimBlockerMask & ~interactableMask;
            int count = Physics.RaycastNonAlloc(ray, _hits, _configuration.AimRange, interactableMask | blockerMask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                Collider collider = hit.collider;
                bool isOfCarrier = carrier != null && collider.attachedRigidbody == carrier;
                if (isOfCarrier != isForCarrier || collider.transform.IsChildOf(player))
                    continue;

                if (IsInMask(collider, interactableMask)) {
                    if (hit.distance < _nearestTarget) {
                        _nearestTarget = hit.distance;
                        target = collider;
                    }
                    if (collider.isTrigger == false && hit.distance < _nearestSolid && IsItemOrUsable(collider)) {
                        _nearestSolid = hit.distance;
                        _solidTarget = collider;
                    }
                } else if (collider.isTrigger == false && hit.distance < _nearestBlocker) {
                    _nearestBlocker = hit.distance;
                }
            }
        }

        private static bool IsItemOrUsable(Collider collider) =>
            collider.GetComponentInParent<Grabbable>() != null || collider.GetComponentInParent<InteractableBase>() != null;

        // The body of what carries the player, standing or seated; a carrier destroyed under the player counts as none
        // (through the interface a destroyed object is not null).
        private Rigidbody FindCarrierBody(Transform player) {
            if (player != _cachedPlayer) {
                _cachedPlayer = player;
                _cachedMovable = player.GetComponent<CharacterMovableBase>();
            }

            ICarrier carrier = _cachedMovable != null ? _cachedMovable.DrivenBody.Rider?.Carrier : null;
            if (carrier is Object carrierObject && carrierObject == null)
                carrier = null;

            if (ReferenceEquals(carrier, _cachedCarrier) == false) {
                _cachedCarrier = carrier;
                _cachedCarrierBody = carrier is Component component ? component.GetComponent<Rigidbody>() : null;
            }

            return _cachedCarrierBody;
        }

        private static Ray MoveToPhysicsPose(Ray ray, Rigidbody body) {
            Transform drawn = body.transform;
            Quaternion turn = body.rotation * Quaternion.Inverse(drawn.rotation);
            return new Ray(body.position + turn * (ray.origin - drawn.position), turn * ray.direction);
        }

        private static bool IsInMask(Collider collider, int mask) =>
            (mask & (1 << collider.gameObject.layer)) != 0;
    }
}
