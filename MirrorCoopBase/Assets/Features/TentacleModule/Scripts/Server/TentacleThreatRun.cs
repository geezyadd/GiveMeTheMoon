using Features.DirectorModule.Contracts;

namespace Features.TentacleModule.Scripts.Server {
    // A tentacle card (the anchor, the grabber) while its tentacle holds on; done once it lets go.
    public sealed class TentacleThreatRun : IThreatRun {
        private readonly TentacleServer _tentacleServer;
        private readonly int _id;
        private bool _isCancelled;

        public bool IsFinished => !_tentacleServer.IsAlive(_id);
        public ThreatOutcome Outcome => !IsFinished ? ThreatOutcome.Running : _isCancelled ? ThreatOutcome.Cancelled : ThreatOutcome.Done;

        public TentacleThreatRun(TentacleServer tentacleServer, int id) {
            _tentacleServer = tentacleServer;
            _id = id;
        }

        public void Cancel() {
            if (!_tentacleServer.IsAlive(_id))
                return;

            _isCancelled = true;
            _tentacleServer.Cancel(_id);
        }
    }
}
