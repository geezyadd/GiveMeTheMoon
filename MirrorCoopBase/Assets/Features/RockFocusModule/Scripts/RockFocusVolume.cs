using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Features.RockFocusModule {
    // The global volume that blurs the picture from one depth on. Made on first use and kept across the maps.
    public sealed class RockFocusVolume : IDisposable {
        private readonly RockFocusConfiguration _configuration;

        private Volume _volume;
        private VolumeProfile _profile;
        private DepthOfField _depthOfField;

        public RockFocusVolume(RockFocusConfiguration configuration) =>
            _configuration = configuration;

        public void Show(float start, float end) {
            EnsureVolume();
            _depthOfField.gaussianStart.value = start;
            _depthOfField.gaussianEnd.value = end;
            _volume.enabled = true;
        }

        public void Hide() {
            if (_volume != null)
                _volume.enabled = false;
        }

        public void Dispose() {
            if (_volume == null)
                return;

            Object.Destroy(_volume.gameObject);
            Object.Destroy(_profile);
        }

        private void EnsureVolume() {
            if (_volume != null)
                return;

            _volume = Object.Instantiate(_configuration.VolumePrefab);
            _volume.name = _configuration.VolumePrefab.name;
            Object.DontDestroyOnLoad(_volume.gameObject);
            // The volume's own copy: the asset is never written to.
            _profile = _volume.profile;
            if (_profile.TryGet(out _depthOfField) == false)
                throw new InvalidOperationException($"{_volume.name} has no {nameof(DepthOfField)} override.");
        }
    }
}
