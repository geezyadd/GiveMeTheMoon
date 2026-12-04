using Features.DirectorModule.Contracts;

namespace Features.TraderModule.Scripts.Server {
    // The trader card runs while its island stands; done once it is gone (left behind, the field's end).
    public sealed class TraderThreatRun : IThreatRun {
        private readonly TraderPlatformServer _traderPlatformServer;

        public bool IsFinished => _traderPlatformServer.HasPlatform == false;
        public ThreatOutcome Outcome => IsFinished ? ThreatOutcome.Done : ThreatOutcome.Running;

        public TraderThreatRun(TraderPlatformServer traderPlatformServer) =>
            _traderPlatformServer = traderPlatformServer;

        public void Cancel() =>
            _traderPlatformServer.Despawn();
    }
}
