using System;

namespace Features.CustomizationModule.Scripts.Saving {
    // The player's last pick as it is saved.
    [Serializable]
    public sealed class AppearanceSaveData {
        public SavedColor Skin;
        public SavedColor Suit;
    }
}
