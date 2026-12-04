using System;

namespace Features.DirectorModule.Contracts {
    // A module registers the handler of a threat card by the card's id (the card's numbers are the director's data).
    public interface IThreatRegistry {
        public IDisposable Register(string threatId, IThreatHandler handler);
    }
}
