using System;
using Features.GameCoreModule.Contracts;
using Mirror;
using UnityEngine;

namespace Features.DiveModule.Opening {
    // Where players are put: the crew at the start of a run, each on a place of its own, or one who comes back.
    public sealed class DiveOpeningPlaces : MonoBehaviour {
        [Tooltip("One per player, in the order they are taken; a place's forward is where the player looks.")]
        [SerializeField] private Transform[] _places = Array.Empty<Transform>();

        private int _next;

        // The places in turn.
        public Pose TakePose() {
            Transform place = _places[_next++ % _places.Length];
            return new Pose(place.position, place.rotation);
        }

        public void ServerLineUp() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (connection.identity == null
                    || connection.identity.TryGetComponent(out IPlayerBodyPlacement placement) == false)
                    continue;

                placement.ServerPlace(TakePose());
            }
        }
    }
}
