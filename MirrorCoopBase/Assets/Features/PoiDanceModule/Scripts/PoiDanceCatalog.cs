using System;
using System.Collections.Generic;
using Features.EmoteModule.Data;

namespace Features.PoiDanceModule {
    // The game's dances as places in the EmoteCatalog, found by their trigger names (the catalog's order may change).
    // A dance list that does not fit the catalog fails loudly: fewer than the minimum, a repeat, a trigger the catalog
    // does not have, or a dance that does not loop.
    public sealed class PoiDanceCatalog : IPoiDanceCatalog {
        private const int MIN_DANCES = 4;

        private readonly PoiDanceConfiguration _poiDanceConfiguration;
        private readonly EmoteCatalog _emoteCatalog;

        public PoiDanceCatalog(PoiDanceConfiguration poiDanceConfiguration, EmoteCatalog emoteCatalog) {
            _poiDanceConfiguration = poiDanceConfiguration;
            _emoteCatalog = emoteCatalog;
        }

        public List<int> ResolveDances() =>
            Resolve(_poiDanceConfiguration.DanceTriggers, _emoteCatalog);

        public string TriggerOf(int emoteIndex) =>
            _emoteCatalog.Emotes[emoteIndex].TriggerName;

        public static List<int> Resolve(IReadOnlyList<string> triggers, EmoteCatalog catalog) {
            if (triggers.Count < MIN_DANCES)
                throw new InvalidOperationException($"[PoiDance] {triggers.Count} dances: at least {MIN_DANCES} are needed.");

            List<int> indices = new(triggers.Count);
            foreach (string trigger in triggers) {
                int index = IndexOf(catalog, trigger);
                if (index < 0)
                    throw new InvalidOperationException($"[PoiDance] The dance '{trigger}' is not in the emote catalog.");

                if (indices.Contains(index))
                    throw new InvalidOperationException($"[PoiDance] The dance '{trigger}' is listed twice.");

                EmoteEntry entry = catalog.Emotes[index];
                if (entry.Clip == null || entry.Clip.isLooping == false)
                    throw new InvalidOperationException($"[PoiDance] The dance '{trigger}' does not loop.");

                indices.Add(index);
            }

            return indices;
        }

        private static int IndexOf(EmoteCatalog catalog, string trigger) {
            for (int i = 0; i < catalog.Emotes.Count; i++) {
                if (catalog.Emotes[i].TriggerName == trigger)
                    return i;
            }

            return -1;
        }
    }
}
