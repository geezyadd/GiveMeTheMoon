using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Network;
using UnityEngine;

namespace Features.ContractModule.Scripts.Server {
    // Server: puts one point of the active contract into the field: its status (Open or Hinted), its platform spawns and
    // its slots are filled
    // from the contract's seed and the point's index (the same contract fills the same), a hint gets its text from the
    // objective's pool (a different one for every point while the pool has them).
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
        private readonly List<HintDefinition> _usedHints = new();
        private readonly List<PoiTag> _slotTags = new();

        public ContractPoiOpener(IReadOnlyActiveContractModel activeContractModel, IContractStateService contractStateService, IPoiVariantLookup poiVariantLookup,
                                 IContractPoiPlatforms contractPoiPlatforms, IPoiSlotFiller poiSlotFiller, IPoiHintChooser poiHintChooser,
                                 IContractDefinitionLookup contractDefinitionLookup, IContractParcelService contractParcelService) {
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
            _poiVariantLookup = poiVariantLookup;
            _contractPoiPlatforms = contractPoiPlatforms;
            _poiSlotFiller = poiSlotFiller;
            _poiHintChooser = poiHintChooser;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractParcelService = contractParcelService;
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

        public void ServerReset() =>
            _usedHints.Clear();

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
                _contractPoiPlatforms.ServerSpawnObject(prefab, platform.Slots[fill.SlotIndex].Pose, instance => Prepare(instance, pointIndex, hint));
            }
        }

        private HintDefinition ChooseHint(GameObject prefab, PoiVariantDefinition variant, System.Random random) {
            if (prefab.GetComponent<PoiHintPickup>() == null || variant.Objective is not IHintPoolSource hintSource || hintSource.HintPool == null)
                return null;

            HintDefinition hint = _poiHintChooser.Choose(hintSource.HintPool, _usedHints, random);
            if (hint != null)
                _usedHints.Add(hint);

            return hint;
        }

        private static void Prepare(GameObject instance, int pointIndex, HintDefinition hint) {
            if (instance.TryGetComponent(out PoiHintPickup pickup))
                pickup.ServerSetHint(pointIndex, hint);
        }
    }
}
