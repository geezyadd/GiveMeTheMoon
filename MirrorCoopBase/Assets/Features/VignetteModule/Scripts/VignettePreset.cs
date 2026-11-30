using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.VignetteModule {
    [Serializable]
    public sealed class VignettePreset {
        [SerializeField] private VignetteType _type;
        [Tooltip("A volume profile with a Vignette override only; it goes over the scene's. Empty: the scene's own vignette.")]
        [SerializeField] private VolumeProfile _profile;

        public VignetteType Type => _type;
        public VolumeProfile Profile => _profile;
    }
}
