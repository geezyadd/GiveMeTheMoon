using System;
using UnityEngine;

namespace Features.SettingsModule.Video {
    // A model detail option of the video settings and the engine's LOD bias it sets.
    [Serializable]
    public sealed class ModelDetailOption {
        [SerializeField] private string _optionId;
        [Tooltip("How far a model keeps its detail; half the value changes to the simpler models, and hides small rocks, twice as near.")]
        [SerializeField] private float _lodBias = 2f;

        public string OptionId => _optionId;
        public float LodBias => _lodBias;
    }
}
