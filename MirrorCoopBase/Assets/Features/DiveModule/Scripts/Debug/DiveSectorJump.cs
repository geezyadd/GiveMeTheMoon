#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DiveModule.Progress;
using Features.RunLogModule.Contracts;

namespace Features.DiveModule.Debugging {
    // Debug only, the server's: puts the dive where a crew stands as it comes to a sector: the sectors before it are
    // empty and what they open is open. What the players have bought by then is the shop's.
    public sealed class DiveSectorJump {
        private readonly DiveSectorRocks _rocks;
        private readonly IRunLog _runLog;
        private DiveProgress _progress;

        public DiveSectorJump(DiveSectorRocks rocks, IRunLog runLog) {
            _rocks = rocks;
            _runLog = runLog;
        }

        public bool IsReady => _progress != null && _rocks.IsReady;

        // The index of the sector the crew is at now.
        public event Action<int> OnJumped;

        public void Attach(DiveProgress progress) =>
            _progress = progress;

        public void Detach(DiveProgress progress) {
            if (_progress == progress)
                _progress = null;
        }

        // earned: what the goods the crew got for it cost.
        public void ServerJump(int sector, int blueprints, long earned) {
            int swept = _rocks.ServerSweep(sector);
            _progress.ServerReachSector(sector, blueprints);
            _progress.ServerAddEarned(earned);
            _runLog.Write("debug_sector", $"to={sector + 1} swept={swept} blueprints={blueprints} earned={earned}");
            OnJumped?.Invoke(sector);
        }
    }
}
#endif
