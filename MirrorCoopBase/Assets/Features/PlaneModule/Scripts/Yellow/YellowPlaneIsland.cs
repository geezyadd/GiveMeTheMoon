using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // The cartridge's island: not in the world until the yellow plane comes to take the crew there, then there for good. Its network
    // objects (the television, the telescopes) stay on, only what is seen and touched of them goes.
    public sealed class YellowPlaneIsland : NetworkBehaviour {
        [Tooltip("Off as a whole while the island is not there: nothing with a network identity.")]
        [SerializeField] private GameObject[] _parts;
        [Tooltip("Off while the island is not there.")]
        [SerializeField] private Behaviour[] _behaviours;
        [Tooltip("The network objects on it.")]
        [SerializeField] private NetworkIdentity[] _networkObjects;

        [SyncVar] private bool _isThere;

        private readonly List<Renderer> _renderers = new();
        private readonly List<Collider> _colliders = new();
        private readonly List<Light> _lights = new();
        private bool _isShown = true;

        public bool IsThere => _isThere;

        [Server]
        public void ServerAppear() =>
            _isThere = true;

        private void Awake() =>
            Show(false);

        private void Update() {
            if (_isShown != _isThere)
                Show(_isThere);
        }

        private void Show(bool isShown) {
            _isShown = isShown;
            foreach (GameObject part in _parts)
                part.SetActive(isShown);
            foreach (Behaviour behaviour in _behaviours)
                behaviour.enabled = isShown;

            if (isShown)
                ShowNetworkObjects();
            else
                HideNetworkObjects();
        }

        // Only what is on now comes back later.
        private void HideNetworkObjects() {
            foreach (NetworkIdentity networkObject in _networkObjects) {
                foreach (Renderer part in networkObject.GetComponentsInChildren<Renderer>(true))
                    if (part.enabled)
                        _renderers.Add(part);
                foreach (Collider part in networkObject.GetComponentsInChildren<Collider>(true))
                    if (part.enabled)
                        _colliders.Add(part);
                foreach (Light part in networkObject.GetComponentsInChildren<Light>(true))
                    if (part.enabled)
                        _lights.Add(part);
            }

            SetNetworkObjects(false);
        }

        private void ShowNetworkObjects() {
            SetNetworkObjects(true);
            _renderers.Clear();
            _colliders.Clear();
            _lights.Clear();
        }

        private void SetNetworkObjects(bool isShown) {
            foreach (Renderer part in _renderers)
                part.enabled = isShown;
            foreach (Collider part in _colliders)
                part.enabled = isShown;
            foreach (Light part in _lights)
                part.enabled = isShown;
        }
    }
}
