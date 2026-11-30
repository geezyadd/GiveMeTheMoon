using System.Collections.Generic;
using Features.ContractModule.Scripts.Server;
using Features.GrabModule.Scripts;
using Mirror;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // Where the cards are put in at an observatory: aim at it and press the interact key; each press makes the
    // server take one card of the active contract the player has: the one in the hand, else a stowed one, so nobody
    // has to take the next one out first. They cannot be taken out again (only pictures of them are shown). The server spawns it, and its own ZenAutoInjecter injects it on every peer.
    public sealed class ContractCardReceiver : InteractableBase {
        private readonly List<Grabbable> _items = new();

        private IContractObservatoryService _contractObservatoryService;

        [Inject]
        private void InjectDependencies(IContractObservatoryService contractObservatoryService) =>
            _contractObservatoryService = contractObservatoryService;

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            HasCard(grab);

        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            grab.CollectItems(_items);
            foreach (Grabbable item in _items) {
                if (item.TryGetComponent(out PoiHintItem card) == false || _contractObservatoryService.ServerTryLoadCard(card.PointIndex) == false)
                    continue;

                grab.ServerConsume(item);
                break;
            }

            _items.Clear();
        }

        private bool HasCard(GrabController grab) {
            if (grab == null)
                return false;

            grab.CollectItems(_items);
            bool hasCard = false;
            foreach (Grabbable item in _items)
                hasCard |= item.TryGetComponent(out PoiHintItem _);

            _items.Clear();
            return hasCard;
        }
    }
}
