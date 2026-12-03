using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // Makes a wrong press's fake card on the server: through the container (its blast needs the explosion service),
    // armed, spawned, then given to the presser like any item; a full hand leaves it on the stand.
    public sealed class PoiFakeCardFactory : IPoiFakeCardFactory {
        private readonly PoiFakeCardsConfiguration _poiFakeCardsConfiguration;
        private readonly IInstantiator _instantiator;

        public PoiFakeCardFactory(PoiFakeCardsConfiguration poiFakeCardsConfiguration, IInstantiator instantiator) {
            _poiFakeCardsConfiguration = poiFakeCardsConfiguration;
            _instantiator = instantiator;
        }

        public void ServerCreate(Pose pose, NetworkIdentity holder) {
            GameObject card = _instantiator.InstantiatePrefab(_poiFakeCardsConfiguration.FakeCardPrefab.gameObject, pose.position, pose.rotation, null);
            card.GetComponent<PoiFakeCard>().ServerArm(NetworkTime.time + _poiFakeCardsConfiguration.FuseSeconds);
            NetworkServer.Spawn(card);
            if (holder != null && holder.TryGetComponent(out GrabController grab))
                grab.ServerGive(card.GetComponent<Grabbable>());
        }
    }
}
