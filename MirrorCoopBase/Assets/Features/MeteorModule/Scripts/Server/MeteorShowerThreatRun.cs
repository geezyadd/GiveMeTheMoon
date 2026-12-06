using Features.DirectorModule.Contracts;
using Features.MeteorModule.Scripts.Core;

namespace Features.MeteorModule.Scripts.Server {
    // The meteor shower card while its shower is in flight; done once the server drops it (every meteor over).
    public sealed class MeteorShowerThreatRun : IThreatRun {
        private readonly MeteorShowerServer _meteorShowerServer;
        private readonly MeteorShower _shower;

        public bool IsFinished => Contains() == false;
        public ThreatOutcome Outcome => IsFinished ? ThreatOutcome.Done : ThreatOutcome.Running;

        public MeteorShowerThreatRun(MeteorShowerServer meteorShowerServer, MeteorShower shower) {
            _meteorShowerServer = meteorShowerServer;
            _shower = shower;
        }

        // The meteors still to launch never will; the ones in flight finish their flight.
        public void Cancel() =>
            _meteorShowerServer.DropPending(_shower);

        private bool Contains() {
            for (int i = 0; i < _meteorShowerServer.Showers.Count; i++) {
                if (_meteorShowerServer.Showers[i] == _shower)
                    return true;
            }

            return false;
        }
    }
}
