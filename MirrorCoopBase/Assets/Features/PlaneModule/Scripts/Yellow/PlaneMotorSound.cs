using Features.AudioModule;
using FMODUnity;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // The motor's loop on this peer: it sounds from the plane as long as the plane is there.
    public sealed class PlaneMotorSound : MonoBehaviour {
        [SerializeField] private EventReference _motor;

        private IAudioService _audio;
        private SoundInstance _sound;

        [Inject]
        private void InjectDependencies(IAudioService audio) =>
            _audio = audio;

        private void OnEnable() =>
            _sound = null;

        // Started here and not in OnEnable: the plane is put in its place only after it has been switched on.
        private void LateUpdate() {
            bool isNew = _sound == null;
            _sound ??= _audio.CreateInstance(_motor);
            _sound.SetPosition(transform.position);
            if (isNew)
                _sound.Start();
        }

        private void OnDisable() =>
            _sound?.Dispose();
    }
}
