namespace Features.DirectorModule.Contracts {
    // A threat that does all it does at once (a breakdown, a spawned swarm).
    public sealed class FinishedThreatRun : IThreatRun {
        public static readonly FinishedThreatRun Done = new(ThreatOutcome.Done);
        public static readonly FinishedThreatRun Failed = new(ThreatOutcome.Failed);

        public bool IsFinished => true;
        public ThreatOutcome Outcome { get; }

        private FinishedThreatRun(ThreatOutcome outcome) =>
            Outcome = outcome;

        public void Cancel() { }
    }
}
