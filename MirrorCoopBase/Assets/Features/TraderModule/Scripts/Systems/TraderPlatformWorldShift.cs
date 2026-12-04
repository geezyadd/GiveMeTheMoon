using Features.GameCoreModule.Contracts;
using Features.TraderModule.Scripts.Network;
using Features.TraderModule.Scripts.Server;
using Mirror;
using UnityEngine;

namespace Features.TraderModule.Scripts.Systems {
    // The trader's island follows a floating-origin shift: the server's own island, a remote client's copy of it (no
    // transform sync).
    public sealed class TraderPlatformWorldShift : IWorldShiftFollower {
        private readonly TraderPlatformServer _traderPlatformServer;

        public TraderPlatformWorldShift(TraderPlatformServer traderPlatformServer) =>
            _traderPlatformServer = traderPlatformServer;

        public void FollowWorldShift(Vector3 delta) {
            if (NetworkServer.active) {
                _traderPlatformServer.Shift(delta);
                return;
            }

            foreach (NetworkIdentity identity in NetworkClient.spawned.Values) {
                if (identity != null && identity.TryGetComponent(out TraderPlatform _))
                    identity.transform.position += delta;
            }
        }
    }
}
