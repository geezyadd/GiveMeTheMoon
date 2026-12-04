namespace Features.DirectorModule.Contracts {
    // A threat that started: the director reads how it ended.
    public interface IThreatRun {
        public bool IsFinished { get; }
        public ThreatOutcome Outcome { get; }
        public void Cancel();
    }
}
