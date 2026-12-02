using System.Collections.Generic;

namespace Features.PoiDanceModule {
    public interface IPoiDanceCatalog {
        // The game's dances as EmoteCatalog places (what the emote packets carry); throws on a list that does not fit.
        public List<int> ResolveDances();

        // The animator trigger of the emote at this place of the catalog.
        public string TriggerOf(int emoteIndex);
    }
}
