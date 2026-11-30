using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.VignetteModule {
    // What each vignette looks like, and the volume that shows the ones over the scene's.
    [CreateAssetMenu(fileName = nameof(VignetteConfiguration) + "_Default", menuName = "Configurations/" + nameof(VignetteConfiguration))]
    public sealed class VignetteConfiguration : ScriptableObject {
        private const string NO_PRESET_FORMAT = "No preset for the vignette {0}.";

        [Tooltip("A global volume with a higher priority than the scenes' own.")]
        [SerializeField] private Volume _volumePrefab;
        [SerializeField] private VignettePreset[] _presets = Array.Empty<VignettePreset>();

        public Volume VolumePrefab => _volumePrefab;
        public IReadOnlyList<VignettePreset> Presets => _presets;

        public VignettePreset Get(VignetteType type) {
            foreach (VignettePreset preset in _presets) {
                if (preset.Type == type)
                    return preset;
            }

            throw new InvalidOperationException(string.Format(NO_PRESET_FORMAT, type));
        }
    }
}
