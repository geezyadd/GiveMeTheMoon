using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // What a player's crosshair points at on another player's visible body. Its ragdoll limbs are on a layer the rope's
    // own aim leaves out (the player's own limbs are in front of the camera), and they are not under their player
    // object: a limb belongs to the player whose visible body is nearest to it. Same assist as for rocks: a sphere along
    // the aim line, at most Aim Assist Max Degrees off it.
    public sealed class GrappleCrewmateAim {
        private const int MAX_HITS = 32;

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];
        private readonly GrappleConfiguration _configuration;
        private readonly NetworkIdentity _self;

        public GrappleCrewmateAim(GrappleConfiguration configuration, NetworkIdentity self) {
            _configuration = configuration;
            _self = self;
        }

        // The nearest crewmate under the crosshair nearer than maxDistance, and where the aim touches them.
        public bool TryAim(Transform view, float maxDistance, out NetworkIdentity crewmate, out Vector3 point) {
            crewmate = null;
            point = default;
            int count = Physics.SphereCastNonAlloc(view.position, Mathf.Max(_configuration.AimAssistRadius, 0.01f),
                view.forward, _hits, maxDistance, _configuration.CrewmateAimMask, QueryTriggerInteraction.Ignore);
            float nearest = maxDistance;
            for (int i = 0; i < count; i++) {
                RaycastHit hit = _hits[i];
                if (hit.distance <= 0f || hit.distance >= nearest
                    || Vector3.Angle(view.forward, hit.point - view.position) > _configuration.AimAssistMaxDegrees)
                    continue;

                NetworkIdentity owner = FindOwner(hit.point);
                if (owner == null || owner == _self)
                    continue;

                crewmate = owner;
                point = hit.point;
                nearest = hit.distance;
            }

            return crewmate != null;
        }

        private NetworkIdentity FindOwner(Vector3 limbPoint) {
            NetworkIdentity owner = null;
            float nearest = _configuration.CrewmateLimbReach;
            foreach (NetworkIdentity identity in NetworkClient.spawned.Values) {
                if (identity == null || identity.TryGetComponent(out PlayerGrapple player) == false)
                    continue;

                float distance = Vector3.Distance(player.Body.Position, limbPoint);
                if (distance >= nearest)
                    continue;

                owner = identity;
                nearest = distance;
            }

            return owner;
        }
    }
}
