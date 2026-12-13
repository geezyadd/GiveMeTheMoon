using System;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Network;
using Features.ShipModule.Scripts;
using Features.ShipModule.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server: spawns the active contract's parcel on its point, marks it on board once a hand takes it, settles the
    // contract when it reaches the contract's receiver at the next station (the reward, a message for everyone, the
    // contract cleared) and marks it lost when it goes away otherwise. A contract that ends while its parcel is still
    // out (declined, a wreck, left behind at takeoff) takes the parcel away.
    public sealed class ContractParcelService : IContractParcelService, IContractParcelSource, IInitializable, IDisposable {
        private const string TAKEN_MESSAGE = "The parcel is on board: bring it to the next station's receiver.";
        private const string DELIVERED_FORMAT = "Contract done: +{0:N0}";
        private const string LOST_MESSAGE = "The parcel is lost.";

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IReadOnlyShipRunModel _shipRunModel;
        private readonly IContractStateService _contractStateService;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly ContractRewardModel _contractRewardModel;
        private readonly IInstantiator _instantiator;

        private ContractParcel _parcel;

        public ContractParcelService(IReadOnlyActiveContractModel activeContractModel, IReadOnlyShipRunModel shipRunModel,
                                     IContractStateService contractStateService, IContractDefinitionLookup contractDefinitionLookup,
                                     ContractRewardModel contractRewardModel, IInstantiator instantiator) {
            _activeContractModel = activeContractModel;
            _shipRunModel = shipRunModel;
            _contractStateService = contractStateService;
            _contractDefinitionLookup = contractDefinitionLookup;
            _contractRewardModel = contractRewardModel;
            _instantiator = instantiator;
        }

        public void Initialize() =>
            _activeContractModel.OnChanged += OnContractChanged;

        public void Dispose() =>
            _activeContractModel.OnChanged -= OnContractChanged;

        public bool TryGetParcel(out ContractParcel parcel) {
            parcel = _parcel;
            return parcel != null;
        }

        public void ServerSpawn(ParcelDefinition parcel, Pose pose) {
            if (parcel == null || parcel.Prefab == null) {
                Debug.LogError("[Contract] The contract's parcel has no prefab.");
                return;
            }

            TakeAway();
            GameObject instance = _instantiator.InstantiatePrefab(parcel.Prefab, pose.position, pose.rotation, null);
            _parcel = instance.GetComponent<ContractParcel>();
            NetworkServer.Spawn(instance);
            _contractStateService.ServerSetParcelState(ContractParcelState.NotTaken);
        }

        public void ServerOnParcelTaken(ContractParcel parcel) {
            if (parcel != _parcel || _activeContractModel.ParcelState != ContractParcelState.NotTaken)
                return;

            _contractStateService.ServerSetParcelState(ContractParcelState.OnBoard);
            _contractStateService.ServerAnnounce(TAKEN_MESSAGE);
        }

        public bool ServerTryDeliver(ContractParcel parcel, ContractParcelReceiver receiver) {
            if (parcel != _parcel || CanDeliver(receiver) == false)
                return false;

            long reward = _activeContractModel.Reward;
            _contractStateService.ServerSetParcelState(ContractParcelState.Delivered);
            _contractRewardModel.ServerEarn(reward);
            _contractStateService.ServerAnnounce(string.Format(DELIVERED_FORMAT, reward));
            TakeAway();
            _contractStateService.ServerClearActive();
            return true;
        }

        public void ServerOnParcelLost(ContractParcel parcel) {
            if (parcel != _parcel)
                return;

            _parcel = null;
            if (HasContract() == false || NetworkServer.active == false)
                return;

            _contractStateService.ServerSetParcelState(ContractParcelState.Lost);
            _contractStateService.ServerAnnounce(LOST_MESSAGE);
        }

        private bool CanDeliver(ContractParcelReceiver receiver) {
            _contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract);
            return ContractDeliveryRule.CanDeliver(HasContract(), _activeContractModel.ParcelState, contract != null ? contract.DeliveryTarget : null,
                receiver.Target, _shipRunModel.Phase == ShipRunPhase.Build, _shipRunModel.LoopIndex, _activeContractModel.LoopIndex);
        }

        // The contract ended (or changed) while its parcel is still out: the parcel goes with it.
        private void OnContractChanged() {
            if (_parcel != null && HasContract() == false)
                TakeAway();
        }

        private void TakeAway() {
            ContractParcel parcel = _parcel;
            _parcel = null;
            if (parcel == null)
                return;

            parcel.ServerMarkSettled();
            if (NetworkServer.active)
                NetworkServer.Destroy(parcel.gameObject);
        }

        private bool HasContract() =>
            string.IsNullOrEmpty(_activeContractModel.ContractId) == false;
    }
}
