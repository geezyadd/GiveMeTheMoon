using System;
using UnityEngine;

namespace Features.SettingsModule.Video {
    // A texture quality option of the video settings: how many of the largest sizes of every texture are left out.
    [Serializable]
    public sealed class TextureQualityOption {
        [SerializeField] private string _optionId;
        [Tooltip("0: full size, 1: half, 2: a quarter.")]
        [SerializeField, Range(0, 3)] private int _skippedSizes;

        public string OptionId => _optionId;
        public int SkippedSizes => _skippedSizes;
    }
}
