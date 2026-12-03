namespace Features.DirectorModule.Contracts {
    // What a threat starts with: its card's id and amount (the handler's own meaning: bugs in a swarm...), the loop and
    // the director's last sample (null outside the director, e.g. in a test).
    public readonly struct ThreatContext {
        public string ThreatId { get; }
        public int Amount { get; }
        public int LoopIndex { get; }
        public IDirectorSignalReader Signals { get; }

        public ThreatContext(string threatId, int amount, int loopIndex, IDirectorSignalReader signals = null) {
            ThreatId = threatId;
            Amount = amount;
            LoopIndex = loopIndex;
            Signals = signals;
        }

        public float ReadSignal(string signalId, float fallback) =>
            Signals != null && Signals.TryRead(signalId, out float value) ? value : fallback;
    }
}
