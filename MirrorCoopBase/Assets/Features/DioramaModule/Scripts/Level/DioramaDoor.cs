using System;
using Features.CutsceneModule;
using Features.DioramaModule.Stand;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Level {
    // Takes the player who uses it into the level or out of it. The server moves the body behind the black screen
    // (DioramaTravel).
    public sealed class DioramaDoor : InteractableBase {
        private const float ARRIVED_METERS = 8f;
        private const float MAX_WAIT_SECONDS = 2f;
        // The body and the player's own camera settle at the new place before the black screen opens.
        private const float SETTLE_SECONDS = 0.2f;

        [SerializeField] private DioramaTravel _travel;
        [SerializeField] private Transform _destination;
        [Tooltip("Closed until this cutscene is over. Empty = always open.")]
        [SerializeField] private NetworkCutscene _openAfter;
        [Tooltip("Closed while this stand's level is off. Empty = the level is there whenever this is.")]
        [SerializeField] private DioramaStand _stand;

        public Transform Destination => _destination;

        // Says nothing about the camera: the server asks this too, and its camera is its own player's.
        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            (_stand == null || _stand.IsLevelOn) && (_openAfter == null || _openAfter.IsOver);

        public override void OwnerUse(Action send) =>
            Travel(send);

        public override void ServerUse(NetworkIdentity user, GrabController grab) =>
            DioramaPlacement.ServerPlace(user, _destination);

        // On the traveller's own peer; the send asks the server to move the body.
        public void Travel(Action send) {
            if (_travel.CanBegin == false)
                return;

            float arrivedAt = 0f;
            Action arrive = () => {
                arrivedAt = Time.time;
                send();
            };
            Func<bool> isOver = () => {
                float waited = Time.time - arrivedAt;
                return waited >= MAX_WAIT_SECONDS || (waited >= SETTLE_SECONDS && IsLocalPlayerThere());
            };
            _travel.Begin(DioramaRoute.Move(arrive, isOver));
        }

        private bool IsLocalPlayerThere() {
            NetworkIdentity player = NetworkClient.localPlayer;
            return player != null && Vector3.Distance(player.transform.position, _destination.position) <= ARRIVED_METERS;
        }
    }
}
