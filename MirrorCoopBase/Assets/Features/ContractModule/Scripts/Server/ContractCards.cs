using System;
using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server, every tick: a card that is gone without being loaded (it drifted off and was removed) is laid out on its
    // point again, which opens again if it was done, so a lost card never makes the contract impossible.
    public sealed class ContractCards : IContractCards, ITickable {
        private const string LOST_MESSAGE = "A card was lost: it is back at its point.";

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;
        private readonly List<LaidOutCard> _cards = new();

        public ContractCards(IReadOnlyActiveContractModel activeContractModel, IContractStateService contractStateService) {
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
        }

        public void ServerAdd(int pointIndex, GameObject card, Func<GameObject> layOutAgain) =>
            _cards.Add(new LaidOutCard(pointIndex, card, layOutAgain));

        public void ServerClear() =>
            _cards.Clear();

        public void Tick() {
            if (NetworkServer.active && _activeContractModel.IsAvailable)
                ServerRestoreLost();
        }

        public void ServerRestoreLost() {
            for (int i = _cards.Count - 1; i >= 0; i--) {
                LaidOutCard card = _cards[i];
                if (card.Instance != null)
                    continue;

                GameObject restored = IsLoaded(card.PointIndex) ? null : card.LayOutAgain();
                if (restored == null) {
                    _cards.RemoveAt(i);
                    continue;
                }

                _cards[i] = new LaidOutCard(card.PointIndex, restored, card.LayOutAgain);
                Reopen(card.PointIndex);
                _contractStateService.ServerAnnounce(LOST_MESSAGE);
            }
        }

        private bool IsLoaded(int pointIndex) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            return pointIndex >= states.Count || states[pointIndex].Status == ContractPoiStatus.Loaded;
        }

        private void Reopen(int pointIndex) {
            ContractPoiState state = _activeContractModel.PoiStates[pointIndex];
            if (state.Status != ContractPoiStatus.Done)
                return;

            state.Status = ContractPoiStatus.Open;
            _contractStateService.ServerSetPoiState(pointIndex, state);
            _contractStateService.ServerSetHintsFound(_activeContractModel.HintsFound - 1);
        }

        private readonly struct LaidOutCard {
            public int PointIndex { get; }
            public GameObject Instance { get; }
            public Func<GameObject> LayOutAgain { get; }

            public LaidOutCard(int pointIndex, GameObject instance, Func<GameObject> layOutAgain) {
                PointIndex = pointIndex;
                Instance = instance;
                LayOutAgain = layOutAgain;
            }
        }
    }
}
