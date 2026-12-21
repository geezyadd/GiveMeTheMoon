using Features.PlayerLifeModule.Scripts;
using Mirror;
using Zenject;

namespace Features.GrappleModule {
    // Server: a dead player's rope lets go, also one whose hook was still on its way when the player died, so nothing
    // pulls the player once they are back.
    public sealed class GrappleDeathRelease : ITickable {
        private readonly IPlayerBodyRegistry _bodies;

        public GrappleDeathRelease(IPlayerBodyRegistry bodies) =>
            _bodies = bodies;

        public void Tick() {
            if (NetworkServer.active == false)
                return;

            foreach (PlayerLifeBody body in _bodies.ServerBodies)
                if (body != null && body.Life != null && body.LifeState == PlayerLifeState.Dead
                    && body.TryGetComponent(out PlayerGrapple grapple))
                    grapple.ServerRelease("died");
        }
    }
}
