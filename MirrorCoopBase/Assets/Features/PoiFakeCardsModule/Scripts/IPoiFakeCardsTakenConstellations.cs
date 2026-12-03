using System.Collections.Generic;

namespace Features.PoiFakeCardsModule {
    public interface IPoiFakeCardsTakenConstellations {
        // Fills the list with the constellations that may not be the riddle's answer (the active contract's regular
        // points'); empty without a contract (the lobby).
        public void Collect(List<string> results);
    }
}
