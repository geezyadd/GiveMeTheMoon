namespace Features.DirectorModule.Contracts {
    public enum ThreatOutcome {
        Running = 0,
        Done = 1,
        // It could not start after all (no hidden spawn point...): the director gives its budget back.
        Failed = 2,
        Cancelled = 3
    }
}
