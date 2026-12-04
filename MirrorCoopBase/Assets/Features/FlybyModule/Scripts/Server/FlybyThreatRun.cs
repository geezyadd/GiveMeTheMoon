using Features.DirectorModule.Contracts;

namespace Features.FlybyModule.Scripts.Server {
    // The flyby card runs while its ship passes; done once it is gone.
    public sealed class FlybyThreatRun : IThreatRun {
        private readonly FlybyServer _flybyServer;

        public bool IsFinished => _flybyServer.HasShip == false;
        public ThreatOutcome Outcome => IsFinished ? ThreatOutcome.Done : ThreatOutcome.Running;

        public FlybyThreatRun(FlybyServer flybyServer) =>
            _flybyServer = flybyServer;

        public void Cancel() =>
            _flybyServer.Despawn();
    }
}
