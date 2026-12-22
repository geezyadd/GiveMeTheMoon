using Features.DiveModule.Progress.Generated;
using Features.NetworkModelModule.Scripts;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Progress {
    // The server's record of the crew's way through a dive: a rock of a tier past the open one opens the shop's stock to
    // it (the light flies from the rock to the shop on every peer), and every earned coin moves the ship's bar.
    public sealed class DiveProgress : DiveProgressBridge {
        [SerializeField] private DiveStockTrail _trail;

        private DiveProgressConfiguration _configuration;
        private IRunLog _runLog;

        [Inject]
        private void InjectDependencies(DiveProgressConfiguration configuration, IRunLog runLog) {
            _configuration = configuration;
            _runLog = runLog;
        }

        public override void OnStartServer() {
            base.OnStartServer();
            ServerSetState(new DiveProgressState { OpenTier = _configuration.StartTier, Earned = 0 });
        }

        [Server]
        public void ServerReachTier(int tier, Vector3 from, PlayerKey opener) {
            if (tier <= State.OpenTier)
                return;

            ServerSetOpenTier(tier);
            _runLog.Write("tier_opened", opener, $"tier={tier} earned={State.Earned}");
            RpcFlyTrail(from);
        }

        // For tests: the whole stock at once, with no rock broken.
        [Server]
        public void ServerOpenAllTiers() =>
            ServerSetOpenTier(int.MaxValue);

        [Server]
        public void ServerAddEarned(long amount) {
            if (amount > 0)
                ServerSetEarned((int)Mathf.Min(int.MaxValue, State.Earned + amount));
        }

        [ClientRpc]
        private void RpcFlyTrail(Vector3 from) =>
            _trail.Fly(from);
    }
}
