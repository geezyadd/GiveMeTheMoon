using System;

namespace Features.CustomizationModule.Scripts.Saving {
    // A colour as plain data for the save file (the JSON of UnityEngine.Color loops on its own properties).
    [Serializable]
    public sealed class SavedColor {
        public float Red;
        public float Green;
        public float Blue;
    }
}
