using System;

namespace Features.RunSaveModule.Data {
    // What the menu shows of a save, kept beside it so that the menu reads no whole run.
    [Serializable]
    public sealed class RunSaveSummary {
        public long SavedAtUnixSeconds;
        public float PlayedSeconds;
        public long Balance;
        public int OpenTier;
        public int PlayerCount;
    }
}
