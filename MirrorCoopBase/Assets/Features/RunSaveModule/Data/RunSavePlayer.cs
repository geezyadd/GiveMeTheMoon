using System;
using System.Collections.Generic;

namespace Features.RunSaveModule.Data {
    // What one player has, under their stable key (PlayerKey).
    [Serializable]
    public sealed class RunSavePlayer {
        public string Key;
        public Dictionary<string, int> Levels = new();
        // The tools and abilities bought in the shop.
        public List<string> HandWeapons = new();
        public int Crystals;
        public long CrystalsWorth;
    }
}
