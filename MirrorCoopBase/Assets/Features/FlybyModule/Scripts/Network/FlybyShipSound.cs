using Features.AudioModule;
using FMODUnity;
using UnityEngine;
using Zenject;

namespace Features.FlybyModule.Scripts.Network {
    // The passing ship's looping 3D sound on this peer: starts where the ship appears, follows it every frame and
    // stops with its fade when the ship goes away.
    public sealed class FlybyShipSound : MonoBehaviour {
        [SerializeField] private EventReference _passSound;

        private IAudioService _audioService;
        private SoundInstance _sound;

        [Inject]
        public void Construct(IAudioService audioService) =>
            _audioService = audioService;

        private void Start() {
            if (_audioService == null)
                return;

            _sound = _audioService.CreateInstance(_passSound);
            _sound.SetPosition(transform.position);
            _sound.Start();
        }

        private void LateUpdate() =>
            _sound?.SetPosition(transform.position);

        private void OnDestroy() =>
            _sound?.Dispose();
    }
}
