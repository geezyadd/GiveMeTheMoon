using Features.DirectorModule.Contracts;

namespace Features.DirectorModule.Editor.Tests {
    internal sealed class FakeThreatHandler : IThreatHandler {
        public bool CanStartResult { get; set; } = true;

        public bool CanStart(in ThreatContext context) =>
            CanStartResult;

        public IThreatRun Start(in ThreatContext context) =>
            FinishedThreatRun.Done;
    }
}
