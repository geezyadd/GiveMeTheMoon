using Features.DioramaModule.Level;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Stand {
    // Shows a television with its level or takes both away, for every player at once, as the host's model says. Its own
    // object stays on: it is the network object.
    public sealed class DioramaStand : NetworkBehaviour {
        // The body and the item in the hand are back outside by then.
        private const float EMPTY_SECONDS = 1f;

        [SerializeField] private GameObject[] _parts;
        [Tooltip("What has to go off on the television's own object.")]
        [SerializeField] private Collider _collider;
        [SerializeField] private Behaviour _visit;
        [Tooltip("Whoever is in it is put out before it goes. Empty = nobody can be inside.")]
        [SerializeField] private DioramaWater _level;
        [SerializeField] private Transform _outSpot;

        [SyncVar(hook = nameof(OnShownSynced))] private bool _isShown;

        private DioramaStandsModel _model;
        private float _emptySince;

        [Inject]
        private void InjectDependencies(DioramaStandsModel model) =>
            _model = model;

        // The parts have woken up by now, so what the network tells them while they are away finds them ready.
        public override void OnStartServer() {
            _isShown = _model.IsOn;
            Show();
        }

        public override void OnStartClient() =>
            Show();

        private void Update() {
            if (isServer == false || _isShown == _model.IsOn)
                return;

            if (_isShown && ServerIsEmpty() == false)
                return;

            _isShown = _model.IsOn;
            Show();
        }

        private bool ServerIsEmpty() {
            if (_level == null)
                return true;

            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (connection.identity == null || _level.IsInLevel(connection.identity) == false)
                    continue;

                DioramaPlacement.ServerPlace(connection.identity, _outSpot);
                _emptySince = Time.time;
            }

            return Time.time >= _emptySince + EMPTY_SECONDS;
        }

        private void OnShownSynced(bool previous, bool current) =>
            Show();

        private void Show() {
            foreach (GameObject part in _parts)
                part.SetActive(_isShown);
            if (_collider != null)
                _collider.enabled = _isShown;
            if (_visit != null)
                _visit.enabled = _isShown;
        }
    }
}
