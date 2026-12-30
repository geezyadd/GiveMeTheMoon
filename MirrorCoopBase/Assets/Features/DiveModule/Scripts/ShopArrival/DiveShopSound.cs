using Features.AudioModule;
using FMODUnity;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.ShopArrival {
    // What the crew hears of the van flying in: its engines, dying down while it settles, and its horn on the way.
    public sealed class DiveShopSound : MonoBehaviour {
        [Tooltip("The sounds come from here.")]
        [SerializeField] private Transform _van;
        [SerializeField] private EventReference _engineSound;
        [SerializeField] private EventReference _hornSound;
        [Tooltip("It honks this long after the start of its flight, seconds.")]
        [SerializeField, Min(0f)] private float _hornSeconds = 4.5f;

        private IAudioService _audioService;
        private SoundInstance _engine;
        private SoundInstance _horn;
        private bool _isHonked;

        [Inject]
        private void InjectDependencies(IAudioService audioService) =>
            _audioService = audioService;

        private void OnDisable() =>
            Silence();

        // Who joins in the middle of the flight does not hear a horn that is already over.
        public void TakeOff(float flightSeconds) {
            _engine = StartAtVan(_engineSound);
            if (flightSeconds <= _hornSeconds)
                _horn = _audioService.CreateInstance(_hornSound);
        }

        // Every frame of the flight, after the van has moved. engineShare: 1 in flight, 0 once it is quiet.
        public void Follow(float flightSeconds, float engineShare) {
            _engine?.SetPosition(_van.position);
            _engine?.SetVolume(engineShare);
            _horn?.SetPosition(_van.position);
            if (_isHonked || flightSeconds < _hornSeconds)
                return;

            _isHonked = true;
            _horn?.Start();
        }

        public void Silence() {
            _engine?.Dispose();
            _engine = null;
            _horn?.Dispose();
            _horn = null;
        }

        private SoundInstance StartAtVan(EventReference sound) {
            SoundInstance instance = _audioService.CreateInstance(sound);
            instance.SetPosition(_van.position);
            instance.Start();
            return instance;
        }
    }
}
