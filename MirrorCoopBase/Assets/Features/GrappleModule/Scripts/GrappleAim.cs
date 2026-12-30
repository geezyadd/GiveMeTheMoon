using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // What a player's crosshair points at for the rope.
    public sealed class GrappleAim {
        // The aim ray has no length limit, so it may pass many rocks: enough room to keep the nearest.
        private const int MAX_HITS = 64;

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];
        private readonly GrappleConfiguration _configuration;
        private readonly NetworkIdentity _self;

        public GrappleAim(GrappleConfiguration configuration, NetworkIdentity self) {
            _configuration = configuration;
            _self = self;
        }

        // The nearest solid hit in the aim mask that is not the player's own body, on the exact aim line; or, nearer
        // than it, what a sphere of Aim Assist Radius swept along the line touches closest to the crosshair (a small
        // rock the line barely misses), at most Aim Assist Max Degrees off it, so a rock the player stands next to,
        // grazed by the sphere far off the crosshair, does not steal the hook.
        public bool TryAim(Transform view, out RaycastHit nearest) {
            bool isFound = TryExact(view, out nearest);
            if (_configuration.AimAssistRadius <= 0f)
                return isFound;

            int count = Physics.SphereCastNonAlloc(view.position, _configuration.AimAssistRadius, view.forward, _hits,
                Mathf.Infinity, _configuration.AimMask, QueryTriggerInteraction.Ignore);
            float limit = isFound ? nearest.distance : Mathf.Infinity;
            if (TryClosestToAim(count, view, limit, out RaycastHit assisted)) {
                nearest = assisted;
                isFound = true;
            }

            return isFound;
        }

        // The nearest solid hit on the exact aim line only.
        public bool TryExact(Transform view, out RaycastHit nearest) {
            int count = Physics.RaycastNonAlloc(view.position, view.forward, _hits, Mathf.Infinity,
                _configuration.AimMask, QueryTriggerInteraction.Ignore);
            return TryNearest(count, out nearest);
        }

        private bool TryNearest(int count, out RaycastHit nearest) {
            nearest = default;
            bool isFound = false;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if ((isFound && hit.distance >= nearest.distance) || IsUsable(hit) == false)
                    continue;

                nearest = hit;
                isFound = true;
            }

            return isFound;
        }

        private bool TryClosestToAim(int count, Transform view, float maxDistance, out RaycastHit closest) {
            closest = default;
            float bestAngle = _configuration.AimAssistMaxDegrees;
            bool isFound = false;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if (hit.distance >= maxDistance || IsUsable(hit) == false)
                    continue;

                float angle = Vector3.Angle(view.forward, hit.point - view.position);
                if (angle > bestAngle)
                    continue;

                closest = hit;
                bestAngle = angle;
                isFound = true;
            }

            return isFound;
        }

        // A hit at distance 0 is a collider a sweep started inside: it has no point. The player's own body is skipped,
        // and so is an object that is no longer spawned here (a rock that just burst keeps its colliders until the end
        // of the frame its destroy message arrived in).
        private bool IsUsable(RaycastHit hit) {
            if (hit.distance <= 0f)
                return false;

            if (hit.collider.GetComponentInParent<RopeProof>() != null)
                return false;

            RopeHandle handle = hit.collider.GetComponentInParent<RopeHandle>();
            NetworkIdentity owner = handle != null ? handle.Rider : hit.collider.GetComponentInParent<NetworkIdentity>();
            if (owner == null)
                return true;

            return owner != _self && owner.netId != 0 && NetworkClient.spawned.ContainsKey(owner.netId);
        }
    }
}
