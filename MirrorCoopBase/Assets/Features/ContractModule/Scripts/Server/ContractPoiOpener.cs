using System;
using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Network;
using Features.PoiChallengeModule;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: puts one point of the active contract into the field: its status (Open or Hinted), its platform spawns and
    // its slots are filled
    // from the contract's seed and the point's index (the same contract fills the same), a hint gets its text from the
    // objective's pool (a different one for every point while the pool has them). With observatories a hint is the
    // point's card: ContractCards lays a lost one out again. On a platform with a reward gate (the dome of a challenge)
    // the card waits until the gate opens; behind a guess gate (the fake cards' plates) the guessed constellation becomes
    // the point's constellation before the card is made at the guessed stand and handed to the guesser.
    public sealed class ContractPoiOpener : IContractPoiOpener {
        private const int POINT_SEED_STEP = 7919;

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;
        private readonly IPoiVariantLookup _poiVariantLookup;
        private readonly IContractPoiPlatforms _contractPoiPlatforms;
        private readonly IPoiSlotFiller _poiSlotFiller;
        private readonly IPoiHintChooser _poiHintChooser;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IContractParcelService _contractParcelService;
        private readonly IContractCards _contractCards;
        private readonly List<HintDefinition> _usedHints = new();
        private readonly List<PoiTag> _slotTags = new();
        private readonly List<ContractPoiGatedCard> _gatedCards = new();

        public ContractPoiOpener(IReadOnlyActiveContractModel activeContractModel, IContractStateService contractStateService, IPoiVariantLookup poiVariantLookup,
                                 IContractPoiPlatforms contractPoiPlatforms, IPoiSlotFiller poiSlotFiller, IPoiHintChooser poiHintChooser,
                                 IContractDefinitionLookup contractDefinitionLookup, IContractParcelService contractParcelService,
                                 IContractCards contractCards) {
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
            _poiVariantLookup = poiVariantLookup;
            _contractPoiPlatforms = contractPoiPlatforms;
            _poiSlotFiller = poiSlotFiller;
            _poiHintChooser = poiHintChooser;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractParcelService = contractParcelService;
            _contractCards = contractCards;
        }

        public void ServerOpen(int pointIndex, ContractPoiStatus status) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            if (pointIndex < 0 || pointIndex >= states.Count)
                return;

            ContractPoiState state = states[pointIndex];
            state.Status = status;
            _contractStateService.ServerSetPoiState(pointIndex, state);
            if (_poiVariantLookup.TryGetVariant(state.VariantId, out PoiVariantDefinition variant) == false)
                return;

            ContractPoiPlatform platform = _contractPoiPlatforms.ServerSpawnPlatform(variant, state.Position);
            if (platform == null)
                return;

            Fill(pointIndex, variant, platform);
            if (state.Role == ContractPoiRole.Parcel)
                LayOutParcel(platform);
        }

        public void ServerOpenParcelPoint() {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                if (states[i].Role == ContractPoiRole.Parcel && states[i].Status == ContractPoiStatus.Closed)
                    ServerOpen(i, ContractPoiStatus.Open);
            }
        }

        // The contract's parcel in the first slot of its tag on the parcel point's platform (else on the platform's root).
        private void LayOutParcel(ContractPoiPlatform platform) {
            if (_contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract) == false)
                return;

            Pose pose = new(platform.transform.position + Vector3.up, platform.transform.rotation);
            foreach (PoiSlot slot in platform.Slots) {
                if (slot != null && slot.Tag == contract.Parcel.SlotTag) {
                    pose = slot.Pose;
                    break;
                }
            }

            pose.position += Vector3.up * contract.Parcel.LayOutHeight;
            _contractParcelService.ServerSpawn(contract.Parcel, pose);
        }

        public void ServerReset() {
            foreach (ContractPoiGatedCard gated in _gatedCards)
                gated.Release();

            _gatedCards.Clear();
            _usedHints.Clear();
            _contractCards.ServerClear();
        }

        private void Fill(int pointIndex, PoiVariantDefinition variant, ContractPoiPlatform platform) {
            System.Random random = new(unchecked(_activeContractModel.Seed + (pointIndex + 1) * POINT_SEED_STEP));
            _slotTags.Clear();
            foreach (PoiSlot slot in platform.Slots)
                _slotTags.Add(slot != null ? slot.Tag : null);

            foreach (PoiSlotFill fill in _poiSlotFiller.Fill(_slotTags, variant, _activeContractModel.LoopIndex, random)) {
                GameObject prefab = fill.Entity.Prefab;
                if (prefab == null)
                    continue;

                HintDefinition hint = ChooseHint(prefab, variant, random);
                string constellation = HintConstellation(pointIndex);
                PoiSlot slot = platform.Slots[fill.SlotIndex];
                float height = fill.Entity.LayOutHeight;
                GameObject SpawnInSlot() =>
                    slot != null ? _contractPoiPlatforms.ServerSpawnObject(prefab, Above(slot.Pose, height), instance => Prepare(instance, pointIndex, hint, constellation)) : null;

                if (hint != null && _contractPoiPlatforms.TryGetRewardGate(platform, out IPoiRewardGate gate)) {
                    WaitForReward(gate, pointIndex, prefab, hint, SpawnInSlot);
                    continue;
                }

                GameObject spawned = SpawnInSlot();
                if (hint != null)
                    AddCard(pointIndex, spawned, SpawnInSlot);
            }
        }

        private void WaitForReward(IPoiRewardGate gate, int pointIndex, GameObject prefab, HintDefinition hint, Func<GameObject> spawnInSlot) {
            if (gate is IPoiGuessRewardGate guessGate) {
                WaitForGuess(guessGate, pointIndex, prefab, hint);
                return;
            }

            WaitForGate(gate, pointIndex, spawnInSlot);
        }

        // The card lies out only once the point's challenge has opened the gate over it.
        private void WaitForGate(IPoiRewardGate gate, int pointIndex, Func<GameObject> spawnInSlot) {
            void OnLaidOut(GameObject card) =>
                AddCard(pointIndex, card, spawnInSlot);

            ContractPoiGatedCard gated = new(gate, spawnInSlot, OnLaidOut);
            _gatedCards.Add(gated);
            gated.Watch();
        }

        // Until the guess the point keeps its planned constellation, but no card is made with it. Once guessed, the
        // guessed one is written to the point first (the observatory reads it from there), and a lost card comes back
        // at the same stand with it.
        private void WaitForGuess(IPoiGuessRewardGate gate, int pointIndex, GameObject prefab, HintDefinition hint) {
            Func<GameObject> layOutAgain = null;
            GameObject LayOutGuessed() {
                string constellation = gate.GuessedConstellationId;
                SetPointConstellation(pointIndex, constellation);
                Pose pose = gate.RewardPose;
                layOutAgain = () => _contractPoiPlatforms.ServerSpawnObject(prefab, pose, instance => Prepare(instance, pointIndex, hint, constellation));
                return layOutAgain();
            }

            void OnLaidOut(GameObject card) {
                gate.ServerHandOver(card);
                AddCard(pointIndex, card, layOutAgain);
            }

            ContractPoiGatedCard gated = new(gate, LayOutGuessed, OnLaidOut);
            _gatedCards.Add(gated);
            gated.Watch();
        }

        private void SetPointConstellation(int pointIndex, string constellationId) {
            ContractPoiState state = _activeContractModel.PoiStates[pointIndex];
            state.ConstellationId = constellationId;
            _contractStateService.ServerSetPoiState(pointIndex, state);
        }

        private void AddCard(int pointIndex, GameObject card, Func<GameObject> layOutAgain) {
            if (HasObservatories())
                _contractCards.ServerAdd(pointIndex, card, layOutAgain);
        }

        private static Pose Above(Pose pose, float height) =>
            new(pose.position + Vector3.up * height, pose.rotation);

        private HintDefinition ChooseHint(GameObject prefab, PoiVariantDefinition variant, System.Random random) {
            if (prefab.GetComponent<PoiHintItem>() == null || variant.Objective is not IHintPoolSource hintSource || hintSource.HintPool == null)
                return null;

            HintDefinition hint = _poiHintChooser.Choose(hintSource.HintPool, _usedHints, random);
            if (hint != null)
                _usedHints.Add(hint);

            return hint;
        }

        private bool HasObservatories() =>
            _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract) && contract.HasObservatories;

        // The constellation a hint on this point names: with observatories the point's own, in a chain the one the next
        // point lies toward.
        private string HintConstellation(int pointIndex) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            if (HasObservatories())
                return states[pointIndex].ConstellationId;

            int next = pointIndex + 1;
            return next < states.Count ? states[next].ConstellationId : null;
        }

        private static void Prepare(GameObject instance, int pointIndex, HintDefinition hint, string constellationId) {
            if (instance.TryGetComponent(out PoiHintItem item))
                item.ServerSetHint(pointIndex, hint, constellationId);
        }
    }
}
