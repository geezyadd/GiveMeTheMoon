using UnityEngine;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // A ball of air round a platform: inside it players breathe and their tanks fill. On the bubble's own object, a
    // sphere 1 m across scaled up, so what is seen is the zone.
    public sealed class AirZone : MonoBehaviour {
        [Tooltip("This far past the surface the ball alone decides, meters: the platform inside gives no air there.")]
        [SerializeField, Min(0f)] private float _ownedMeters = 15f;

        [Tooltip("The shop's bubble: jetpacks refill inside. Off on the bubbles away from the shop.")]
        [SerializeField] private bool _isShop = true;

        private AirZones _zones;
        private bool _isRegistered;

        public bool IsShop =>
            _isShop;

        public float Radius =>
            transform.lossyScale.x * 0.5f;

        public float OwnedRadius =>
            Radius + _ownedMeters;

        [Inject]
        private void InjectDependencies(AirZones zones) {
            _zones = zones;
            Register();
        }

        private void OnEnable() =>
            Register();

        private void OnDisable() {
            if (_isRegistered)
                _zones.Remove(this);
            _isRegistered = false;
        }

        private void Register() {
            if (_isRegistered || _zones == null || isActiveAndEnabled == false)
                return;

            _zones.Add(this);
            _isRegistered = true;
        }
    }
}
