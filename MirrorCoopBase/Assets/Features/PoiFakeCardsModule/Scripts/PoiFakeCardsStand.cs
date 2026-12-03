using System;
using Features.GrabModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // A low stand at a plate's edge with a card's look-alike on it (no Grabbable: what it is, the real card or a fake,
    // the server decides only after the press, so no client knows the answer). E sends the press with the set this peer
    // shows, so a press made on an old set never counts in a new one; the server checks reach and that the presser
    // lives. The card shows only while a set is up.
    public sealed class PoiFakeCardsStand : InteractableBase {
        [SerializeField] private PoiFakeCards _riddle;
        [Tooltip("This stand's plate in the riddle's plate order.")]
        [SerializeField, Min(0)] private int _index;
        [SerializeField] private GameObject _card;
        [Tooltip("Where a card made here (real or fake) lies.")]
        [SerializeField] private Transform _cardPoint;

        private InteractionReach _interactionReach;

        public Pose CardPose =>
            new(_cardPoint.position, _cardPoint.rotation);

        [Inject]
        private void InjectDependencies(InteractionReach interactionReach) =>
            _interactionReach = interactionReach;

        private void Update() =>
            _card.SetActive(_riddle.IsSetShown(NetworkTime.time));

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _riddle.IsSetShown(NetworkTime.time);

        public override void OwnerUse(Action send) =>
            CmdPress(_riddle.SetNumber);

        [Command(requiresAuthority = false)]
        private void CmdPress(int setNumber, NetworkConnectionToClient sender = null) {
            NetworkIdentity presser = sender?.identity;
            if (presser == null || IsAlive(presser) == false || _interactionReach.Contains(presser.transform, transform.position) == false)
                return;

            _riddle.ServerPress(_index, setNumber, presser);
        }

        private static bool IsAlive(NetworkIdentity player) =>
            player.TryGetComponent(out PlayerLifeBody body) && body.LifeState == PlayerLifeState.Alive;
    }
}
