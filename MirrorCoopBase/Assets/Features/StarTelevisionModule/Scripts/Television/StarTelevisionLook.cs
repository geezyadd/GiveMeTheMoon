using Features.CameraModule.Scripts;
using Features.TelescopeModule.Models;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.StarTelevisionModule.Television {
    // Who found the last constellation watches the cartridge come out: once they are off the telescope their view turns to
    // the television and stays on it until it is over. Not when they have gone far away meanwhile.
    public sealed class StarTelevisionLook : MonoBehaviour {
        [SerializeField] private StarTelevision _television;
        [SerializeField] private Transform _glass;
        [SerializeField] private Transform _landing;
        [Tooltip("The middle of the view: 0 the glass, 1 where the cartridge lands.")]
        [SerializeField, Range(0f, 1f)] private float _towardLanding = 0.3f;
        [SerializeField, Min(0f)] private float _maxDistance = 30f;

        private CameraLookTarget _lookTarget;
        private LocalTelescopeModel _localTelescope;
        private bool _isWatching;

        [Inject]
        private void InjectDependencies(CameraLookTarget lookTarget, LocalTelescopeModel localTelescope) {
            _lookTarget = lookTarget;
            _localTelescope = localTelescope;
        }

        private void Update() {
            NetworkIdentity player = NetworkClient.localPlayer;
            bool isWatching = _television.IsShowFor(player) && _localTelescope.Current == null
                              && Vector3.Distance(player.transform.position, _glass.position) <= _maxDistance;
            if (isWatching == _isWatching)
                return;

            _isWatching = isWatching;
            if (isWatching)
                _lookTarget.Begin(this, Vector3.Lerp(_glass.position, _landing.position, _towardLanding));
            else
                _lookTarget.End(this);
        }

        private void OnDisable() {
            if (_isWatching)
                _lookTarget.End(this);
            _isWatching = false;
        }
    }
}
