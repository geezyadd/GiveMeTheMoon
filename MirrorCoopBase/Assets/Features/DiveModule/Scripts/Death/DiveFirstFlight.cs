using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Death {
    // Server: who is still on the first flight of the run. It ends for a player near the shop.
    public sealed class DiveFirstFlight : MonoBehaviour {
        [SerializeField] private Transform _shop;
        [Tooltip("A player this near the shop has arrived, metres.")]
        [SerializeField, Min(1f)] private float _arrivalMeters = 40f;

        private DiveFirstFlightModel _model;

        [Inject]
        private void InjectDependencies(DiveFirstFlightModel model) =>
            _model = model;

        private void OnDestroy() =>
            _model?.Clear();

        public void ServerBegin() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null)
                    _model.Begin(connection.identity.netId);
        }

        private void Update() {
            if (NetworkServer.active == false)
                return;

            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values)
                if (connection.identity != null && _model.IsOn(connection.identity.netId) &&
                    connection.identity.TryGetComponent(out PlayerCrystals player) &&
                    (player.Position - _shop.position).sqrMagnitude < _arrivalMeters * _arrivalMeters)
                    _model.End(connection.identity.netId);
        }
    }
}
