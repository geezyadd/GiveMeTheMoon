using Features.NetworkModelModule.Scripts;
using Features.PoiChallengeModule;
using Mirror;
using UnityEngine;

namespace Features.PoiPathModule {
    // Server: the first player who walks the path honestly to its finish completes the point's challenge (it opens the
    // dome for everyone); a completed challenge ignores the rest.
    public sealed class PoiPathFinishChallenge : NetworkBehaviour {
        [SerializeField] private PoiPath _path;
        [SerializeField] private PoiChallenge _challenge;

        public override void OnStartServer() =>
            _path.OnServerFinished += OnPathFinished;

        public override void OnStopServer() =>
            _path.OnServerFinished -= OnPathFinished;

        private void OnPathFinished(PlayerKey player) =>
            _challenge.ServerComplete(player);
    }
}
