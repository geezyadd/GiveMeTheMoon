using System;
using System.Collections.Generic;

namespace Features.RunSaveModule.Data {
    // A dive run as it is written to disk. Upgrades, tools and rock classes are named, not numbered: a build with a changed
    // list still reads an older save.
    [Serializable]
    public sealed class RunSaveData {
        public float PlayedSeconds;
        public long Balance;
        public int OpenTier;
        public int Earned;
        // Of the player who has the most.
        public int Experience;
        // Every player's own, by their stable key. Empty in a save from before 2026-12-30.
        public Dictionary<string, int> PlayerExperience = new();
        public int Blueprints;
        // How many players the field was laid out for; 0 in a save from before the sectors.
        public int Crew;
        public Dictionary<string, int> CrewLevels = new();
        public List<RunSavePlayer> Players = new();
        // One per cartridge of the yellow plane, in its order (DioramaCartridgeState).
        public List<int> Cartridges = new();
        // The rock size classes the numbers in Field mean.
        public List<string> RockClasses = new();
        // The rocks and the air islands, packed (RunSaveFieldCodec).
        public byte[] Field = Array.Empty<byte>();
    }
}
