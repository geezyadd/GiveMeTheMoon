using System;
using Features.AudioModule;
using Features.CharacterMovableModule.Scripts;
using Features.VfxModule;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule.Sale {
    // A sold crystal as every peer sees it: it pops out of the player, flies into the shop's window and bursts there, and
    // the shop pulses; the seller hears it. Only the look: the server sells (ShopModule's CrystalTrader).
    public sealed class CrystalSaleFlights : MonoBehaviour {
        // The pop goes up and to a random side, so the player does not hide the crystals.
        private const float SIDE_SHARE = 1.5f;

        [Tooltip("The crystal prefabs, 1 m long each.")]
        [SerializeField] private DiveCrystalFlight[] _crystals = Array.Empty<DiveCrystalFlight>();
        [Tooltip("Where the crystals go in; its forward is the way the burst points, out of the window.")]
        [SerializeField] private Transform _window;
        [SerializeField] private CrystalShopPulse _pulse;
        [Tooltip("The picture of a heavy crystal, 1 m long.")]
        [SerializeField] private DiveCrystalFlight _heavyCrystal;

        private readonly DiveCrystalPitchClimb _pitch = new();
        private CrystalSaleConfiguration _configuration;
        private DiveAsteroidFieldConfiguration _crystalConfiguration;
        private IVfxService _vfx;
        private IAudioService _audio;

        [Inject]
        private void InjectDependencies(CrystalSaleConfiguration configuration,
            DiveAsteroidFieldConfiguration crystalConfiguration, IVfxService vfx, IAudioService audio) {
            _configuration = configuration;
            _crystalConfiguration = crystalConfiguration;
            _vfx = vfx;
            _audio = audio;
        }

        // Strength 1 is an average crystal.
        public void Fly(CharacterMovableBase seller, float strength) {
            Vector3 origin = DiveCrystalTarget.Point(seller);
            DiveCrystalFlight crystal =
                Instantiate(_crystals[Random.Range(0, _crystals.Length)], origin, Random.rotationUniform);
            Vector2 length = _configuration.CrystalLength;
            crystal.transform.localScale = Vector3.one * Random.Range(length.x, length.y);
            SceneManager.MoveGameObjectToScene(crystal.gameObject, gameObject.scene);

            Vector2 side = Random.insideUnitCircle * SIDE_SHARE;
            Vector3 pop = new Vector3(side.x, 1f, side.y).normalized * _configuration.ThrowSpeed;
            bool isOwnSale = seller.isLocalPlayer;
            crystal.Fly(new DiveCrystalThrow(origin, pop,
                Random.insideUnitSphere * _crystalConfiguration.CrystalSpinDegreesPerSecond,
                _configuration.SlowdownSeconds, _configuration.HoldSeconds, _configuration.FlySeconds),
                () => _window != null ? _window.position : (Vector3?)null, _crystalConfiguration,
                _ => Land(strength, isOwnSale));
        }

        // A heavy crystal goes in from where it was hauled to, whole; the crew earned it together, so everyone hears it.
        public void FlyHeavy(Vector3 position, Quaternion rotation, float length) {
            DiveCrystalFlight crystal = Instantiate(_heavyCrystal, position, rotation);
            crystal.transform.localScale = Vector3.one * length;
            SceneManager.MoveGameObjectToScene(crystal.gameObject, gameObject.scene);
            crystal.Fly(new DiveCrystalThrow(position, Vector3.up * _configuration.ThrowSpeed,
                Random.insideUnitSphere * _crystalConfiguration.CrystalSpinDegreesPerSecond,
                _configuration.SlowdownSeconds, _configuration.HeavyHoldSeconds, _configuration.HeavyFlySeconds),
                () => _window != null ? _window.position : (Vector3?)null, _crystalConfiguration,
                _ => Land(_configuration.LastStrength, true));
        }

        private void Land(float strength, bool isOwnSale) {
            _pulse.Play(strength);
            if (_configuration.Burst != null)
                _vfx.Play(_configuration.Burst, _window.position, _window.rotation, _configuration.BurstScale * strength);
            if (isOwnSale)
                _audio.PlayOneShot2D(_crystalConfiguration.CollectSound, _pitch.Next(Time.time,
                    _crystalConfiguration.CollectPitchStepSemitones, _crystalConfiguration.CollectPitchMaxSemitones,
                    _crystalConfiguration.CollectPitchResetSeconds));
        }
    }
}
