using System;
using UnityEngine;

namespace Features.SettingsModule.Video {
    // What an option of the ambient occlusion setting draws with.
    [Serializable]
    public sealed class AmbientOcclusionOption {
        [SerializeField] private string _optionId;
        [Tooltip("The renderer in the URP asset's list.")]
        [SerializeField, Min(0)] private int _renderer;

        public string OptionId => _optionId;
        public int Renderer => _renderer;
    }
}
