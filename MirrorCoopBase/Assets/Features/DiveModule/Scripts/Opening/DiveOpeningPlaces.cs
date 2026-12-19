using System;
using Features.GameCoreModule.Contracts;
using Mirror;
using UnityEngine;

namespace Features.DiveModule.Opening {
    // Where the crew stands at the start of a run: the server puts each player on a place of its own.
    public sealed class DiveOpeningPlaces : MonoBehaviour {
        [Tooltip("One per player, in the order they are taken; a place's forward is where the player looks.")]
        [SerializeField] private Transform[] _places = Array.Empty<Transform>();

        public void ServerLineUp() {
            int index = 0;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                if (connection.identity == null
                    || connection.identity.TryGetComponent(out IPlayerBodyPlacement placement) == false)
                    continue;

                Transform place = _places[index++ % _places.Length];
                placement.ServerPlace(new Pose(place.position, place.rotation));
            }
        }
    }
}
