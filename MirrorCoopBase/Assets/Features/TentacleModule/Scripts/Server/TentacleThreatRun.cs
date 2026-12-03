using Features.DirectorModule.Contracts;
using Features.TentacleModule.Scripts.Core;

namespace Features.TentacleModule.Scripts.Server {
    // The anchor card while its tentacle holds the ship; done once it lets go.
    public sealed class TentacleThreatRun : IThreatRun {
        private readonly TentacleServer _tentacleServer;
        private readonly int _id;
        private bool _isCancelled;

        public bool IsFinished => !_tentacleServer.TryGet(_id, out _);
        public ThreatOutcome Outcome => !IsFinished ? ThreatOutcome.Running : _isCancelled ? ThreatOutcome.Cancelled : ThreatOutcome.Done;

        public TentacleThreatRun(TentacleServer tentacleServer, int id) {
            _tentacleServer = tentacleServer;
            _id = id;
        }

        public void Cancel() {
            if (!_tentacleServer.TryGet(_id, out TentacleAnchor anchor))
                return;

            _isCancelled = true;
            _tentacleServer.End(anchor, false);
        }
    }
}
