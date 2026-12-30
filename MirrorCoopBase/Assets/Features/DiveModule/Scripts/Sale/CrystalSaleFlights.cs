using System;
using Features.AudioModule;
using Features.CharacterMovableModule.Scripts;
using Features.VfxModule;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Features.DiveModule.Sale {
    // A sold crystal as every peer sees it: it pops out of the player, flies into the receiver by the shop and bursts there,
    // and the receiver pulses; the seller hears it. Only the look: the server sells (ShopModule's CrystalTrader).
    public sealed class CrystalSaleFlights : MonoBehaviour {
        // The pop goes up and to a random side, so the player does not hide the crystals.
        private const float SIDE_SHARE = 1.5f;

        [Tooltip("The crystal prefabs, 1 m long each.")]
        [SerializeField] private DiveCrystalFlight[] _crystals = Array.Empty<DiveCrystalFlight>();
        [Tooltip("Where the crystals go in; its forward is the way the burst points, out of the mouth.")]
        [SerializeField] private Transform _window;
        [SerializeField] private CrystalShopPulse _pulse;

        private CrystalSaleConfiguration _configuration;
        private DiveAsteroidFieldConfiguration _crystalConfiguration;
        private IVfxService _vfx;
        private DiveCrystalChime _chime;
        private DiveCrystalFlightPool _pool;

        [Inject]
        private void InjectDependencies(CrystalSaleConfiguration configuration,
            DiveAsteroidFieldConfiguration crystalConfiguration, IVfxService vfx, IAudioService audio,
            DiveCrystalFlightPool pool) {
            _pool = pool;
            _configuration = configuration;
            _crystalConfiguration = crystalConfiguration;
            _vfx = vfx;
            _chime = new DiveCrystalChime(audio, crystalConfiguration);
        }

        // Strength 1 is an average crystal.
        public void Fly(CharacterMovableBase seller, float strength) {
            Vector3 origin = DiveCrystalTarget.Point(seller);
            DiveCrystalFlight crystal = _pool.Take(_crystals[Random.Range(0, _crystals.Length)], gameObject.scene);
            Vector2 length = _configuration.CrystalLength;

            Vector2 side = Random.insideUnitCircle * SIDE_SHARE;
            Vector3 pop = new Vector3(side.x, 1f, side.y).normalized * _configuration.ThrowSpeed;
            bool isOwnSale = seller.isLocalPlayer;
            crystal.Fly(new DiveCrystalThrow(origin, pop,
                Random.insideUnitSphere * _crystalConfiguration.CrystalSpinDegreesPerSecond,
                _configuration.SlowdownSeconds, _configuration.HoldSeconds, _configuration.FlySeconds),
                Random.rotationUniform, Random.Range(length.x, length.y),
                () => _window != null ? _window.position : (Vector3?)null,
                _ => Land(strength, isOwnSale));
        }

        private void Land(float strength, bool isOwnSale) {
            _pulse.Play(strength);
            if (_configuration.Burst != null)
                _vfx.Play(_configuration.Burst, _window.position, _window.rotation, _configuration.BurstScale * strength);
            if (isOwnSale)
                _chime.Play(Time.time);
        }
    }
}
