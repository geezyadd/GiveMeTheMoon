using System.Collections.Generic;
using Mirror;
using Zenject;

namespace Features.HandHoldModule {
    // On the server, each physics step: breaks the grips HandHoldPairing says are over and makes the new ones, writing
    // every player's synced partner.
    public sealed class HandHoldPairingSystem : IFixedTickable {
        private readonly HandHoldRegistry _handHoldRegistry;
        private readonly HandHoldConfiguration _handHoldConfiguration;
        private readonly HandHoldPairing _pairing = new();
        private readonly List<HandHoldCandidate> _candidates = new();
        private readonly List<uint> _breaks = new();
        private readonly List<HandHoldPair> _pairs = new();

        public HandHoldPairingSystem(HandHoldRegistry handHoldRegistry, HandHoldConfiguration handHoldConfiguration) {
            _handHoldRegistry = handHoldRegistry;
            _handHoldConfiguration = handHoldConfiguration;
        }

        public void FixedTick() {
            if (NetworkServer.active == false || _handHoldRegistry.Players.Count == 0)
                return;

            CollectCandidates();
            _pairing.Resolve(_candidates, _handHoldConfiguration.PairRange, _handHoldConfiguration.BreakDistance,
                _breaks, _pairs);
            foreach (uint id in _breaks)
                SetPartner(id, HandHoldPairing.NO_PARTNER);
            foreach (HandHoldPair pair in _pairs) {
                SetPartner(pair.FirstId, pair.SecondId);
                SetPartner(pair.SecondId, pair.FirstId);
            }
        }

        private void CollectCandidates() {
            _candidates.Clear();
            foreach (PlayerHandHold player in _handHoldRegistry.Players)
                _candidates.Add(new HandHoldCandidate(player.netId, player.ServerPosition, player.ServerCanHold,
                    player.PartnerId));
        }

        private void SetPartner(uint id, uint partnerId) {
            foreach (PlayerHandHold player in _handHoldRegistry.Players)
                if (player.netId == id)
                    player.ServerSetPartner(partnerId);
        }
    }
}
