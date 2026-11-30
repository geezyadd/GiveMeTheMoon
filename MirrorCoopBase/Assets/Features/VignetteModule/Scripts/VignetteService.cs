using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Features.VignetteModule {
    // Shows a vignette with a global volume over the scene's: the preset's profile in it, or, for a preset without one,
    // the volume off, so the scene's own vignette is seen. The volume is made on first use and kept across the maps.
    public sealed class VignetteService : IVignetteService, IDisposable {
        private readonly VignetteConfiguration _vignetteConfiguration;

        private Volume _volume;

        public VignetteType Current { get; private set; } = VignetteType.Default;

        public VignetteService(VignetteConfiguration vignetteConfiguration) =>
            _vignetteConfiguration = vignetteConfiguration;

        public void Show(VignetteType type) {
            VolumeProfile profile = _vignetteConfiguration.Get(type).Profile;
            Current = type;
            if (profile == null && _volume == null)
                return;

            EnsureVolume();
            _volume.sharedProfile = profile;
            _volume.enabled = profile != null;
        }

        public void Dispose() {
            if (_volume != null)
                Object.Destroy(_volume.gameObject);
        }

        private void EnsureVolume() {
            if (_volume != null)
                return;

            _volume = Object.Instantiate(_vignetteConfiguration.VolumePrefab);
            _volume.name = _vignetteConfiguration.VolumePrefab.name;
            Object.DontDestroyOnLoad(_volume.gameObject);
        }
    }
}
