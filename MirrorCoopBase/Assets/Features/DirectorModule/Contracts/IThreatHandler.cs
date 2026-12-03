namespace Features.DirectorModule.Contracts {
    // The code of one or more threat cards, in the module that owns what the threat does (bugs, breakdowns...).
    public interface IThreatHandler {
        // A check the data cannot make (a ship to attack, something left to break).
        public bool CanStart(in ThreatContext context);
        public IThreatRun Start(in ThreatContext context);
    }
}
