using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Network;
using Features.ContractModule.Scripts.Server;
using Features.GameCoreModule.Contracts;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.ContractModule.Scripts.Systems {
    // The contract's points follow a floating-origin shift: on the server the platforms and the points' places in the
    // synced model; on a remote client its copies of them and of what stands on them (no transform sync). A carried item
    // on a point (a hint) is left to the ship's shift of every grabbable item, so it is not moved twice.
    public sealed class ContractPoiWorldShift : IWorldShiftFollower {
        private readonly IContractPoiPlatforms _contractPoiPlatforms;
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractStateService _contractStateService;

        public ContractPoiWorldShift(IContractPoiPlatforms contractPoiPlatforms, IReadOnlyActiveContractModel activeContractModel,
                                     IContractStateService contractStateService) {
            _contractPoiPlatforms = contractPoiPlatforms;
            _activeContractModel = activeContractModel;
            _contractStateService = contractStateService;
        }

        public void FollowWorldShift(Vector3 delta) {
            if (NetworkServer.active == false) {
                ShiftClientPlatforms(delta);
                return;
            }

            _contractPoiPlatforms.ServerShift(delta);
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                ContractPoiState state = states[i];
                bool isPlaced = state.Status != ContractPoiStatus.Closed || state.Position != Vector3.zero;
                if (isPlaced == false)
                    continue;

                state.Position += delta;
                _contractStateService.ServerSetPoiState(i, state);
            }
        }

        private static void ShiftClientPlatforms(Vector3 delta) {
            foreach (NetworkIdentity identity in NetworkClient.spawned.Values) {
                bool isStanding = identity != null && identity.TryGetComponent(out ContractPoiObject _) && identity.TryGetComponent(out Grabbable _) == false;
                if (isStanding)
                    identity.transform.position += delta;
            }
        }
    }
}
