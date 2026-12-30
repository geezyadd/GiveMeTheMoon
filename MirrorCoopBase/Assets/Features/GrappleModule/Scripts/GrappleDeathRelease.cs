using Features.PlayerLifeModule.Scripts;
using Mirror;
using Zenject;

namespace Features.GrappleModule {
    // Server: a dead or fainted player's rope lets go, also one whose hook was still on its way when the player died, so nothing
    // pulls the player once they are back. So does a rope hooked to a player who died: it would drag its owner after the
    // body to where it comes back.
    public sealed class GrappleDeathRelease : ITickable {
        private readonly IPlayerBodyRegistry _bodies;

        public GrappleDeathRelease(IPlayerBodyRegistry bodies) =>
            _bodies = bodies;

        public void Tick() {
            if (NetworkServer.active == false)
                return;

            foreach (PlayerLifeBody body in _bodies.ServerBodies) {
                if (body == null || body.Life == null || body.TryGetComponent(out PlayerGrapple grapple) == false)
                    continue;

                if (IsDead(body) || body.IsFainted)
                    grapple.ServerRelease(body.IsFainted ? "fainted" : "died");
                else if (IsHookedToDead(grapple))
                    grapple.ServerRelease("target_died");
            }
        }

        private static bool IsDead(PlayerLifeBody body) =>
            body.LifeState == PlayerLifeState.Dead;

        private bool IsHookedToDead(PlayerGrapple grapple) {
            if (grapple.Anchor.IsHooked == false)
                return false;

            foreach (PlayerLifeBody body in _bodies.ServerBodies)
                if (body != null && body.Life != null && body.netId == grapple.Anchor.TargetNetId)
                    return IsDead(body);

            return false;
        }
    }
}
