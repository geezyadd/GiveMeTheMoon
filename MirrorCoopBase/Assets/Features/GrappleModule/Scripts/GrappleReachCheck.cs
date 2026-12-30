using Features.DiveModule;
using Mirror;
using UnityEngine;

namespace Features.GrappleModule {
    // Whether a shot of the rope along the view would hook something worth a mark on the crosshair: by the rope's own aim
    // and reach, so the mark never promises more than the rope does. Also while a rope flies the player: the next target can
    // be picked on the way. Not what the rope is on already, and from a floor only rocks and crewmates, or the mark would
    // stay on over the platform.
    public sealed class GrappleReachCheck {
        private readonly GrappleAim _aim;
        private readonly GrappleCrewmateAim _crewmateAim;
        private readonly PlayerGrapple _grapple;

        public GrappleReachCheck(GrappleAim aim, GrappleCrewmateAim crewmateAim, PlayerGrapple grapple) {
            _aim = aim;
            _crewmateAim = crewmateAim;
            _grapple = grapple;
        }

        public bool WouldHook(Transform view, bool isOnFloor) {
            bool isAimed = _aim.TryAim(view, out RaycastHit hit);
            if (_crewmateAim.TryAim(view, isAimed ? hit.distance : Mathf.Infinity, out NetworkIdentity crewmate, out Vector3 touched))
                return _grapple.IsInReach(touched) && IsHookedTo(crewmate) == false;

            if (isAimed == false || _grapple.IsInReach(hit.point) == false)
                return false;

            var target = hit.collider.GetComponentInParent<NetworkIdentity>();
            bool isStill = RockGround.TryGetStill(hit.collider, out MeshCollider still);
            bool isRock = target != null ? target.TryGetComponent(out DiveAsteroid _) : isStill;
            if (isOnFloor && isRock == false)
                return false;

            if (_grapple.IsLetGo || _grapple.TryGetRock(out RockGround hooked) == false)
                return true;

            return target != null ? hooked.Rock != target : isStill == false || hooked.Still != still;
        }

        private bool IsHookedTo(NetworkIdentity target) =>
            _grapple.Anchor.IsHooked && _grapple.IsLetGo == false && _grapple.Anchor.TargetNetId == target.netId;
    }
}
