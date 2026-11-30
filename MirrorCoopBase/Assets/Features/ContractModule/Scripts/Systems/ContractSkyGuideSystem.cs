using System.Collections.Generic;
using Features.ConstellationModule.Data;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.GameCoreModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // Every peer, every frame: while a point waits to be found by its constellation (Hinted), the sky turns slowly so
    // that constellation lies toward the point from the ship, even after the ship strayed; within the discovery radius
    // it holds still (the point is near, and the way to it turns fast there). With no such point it turns back to the
    // painted sky at the same rate. Every peer works it out from the synced contract and its own copy of the ship.
    public sealed class ContractSkyGuideSystem : ITickable {
        private const float NO_YAW = 0f;

        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IContractConstellations _contractConstellations;
        private readonly IContractDefinitionLookup _contractDefinitionLookup;
        private readonly IShipPositionSource _shipPositionSource;
        private readonly ConstellationSkyYawModel _constellationSkyYawModel;
        private readonly ContractSkyConfiguration _contractSkyConfiguration;

        public ContractSkyGuideSystem(IReadOnlyActiveContractModel activeContractModel, IContractConstellations contractConstellations,
                                      IContractDefinitionLookup contractDefinitionLookup, IShipPositionSource shipPositionSource,
                                      ConstellationSkyYawModel constellationSkyYawModel, ContractSkyConfiguration contractSkyConfiguration) {
            _activeContractModel = activeContractModel;
            _contractConstellations = contractConstellations;
            _contractDefinitionLookup = contractDefinitionLookup;
            _shipPositionSource = shipPositionSource;
            _constellationSkyYawModel = constellationSkyYawModel;
            _contractSkyConfiguration = contractSkyConfiguration;
        }

        public void Tick() {
            float current = _constellationSkyYawModel.YawDegrees;
            float target = FindTarget(current);
            float step = _contractSkyConfiguration.MaxSkyTurnDegreesPerSecond * Time.deltaTime;
            _constellationSkyYawModel.SetYaw(ContractSkyGuideRule.Step(current, target, step));
        }

        private float FindTarget(float current) {
            if (_activeContractModel.IsAvailable == false || TryFindHinted(out ContractPoiState point) == false)
                return NO_YAW;

            if (_shipPositionSource.TryGetShipPosition(out Vector3 ship) == false
                || _contractConstellations.TryGetDirection(point.ConstellationId, out Vector3 constellation) == false)
                return current;

            return IsWithinDiscovery(ship, point.Position) ? current : ContractSkyGuideRule.TargetYaw(constellation, ship, point.Position, current);
        }

        private bool TryFindHinted(out ContractPoiState point) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                if (states[i].Status == ContractPoiStatus.Hinted && string.IsNullOrEmpty(states[i].ConstellationId) == false) {
                    point = states[i];
                    return true;
                }
            }

            point = default;
            return false;
        }

        private bool IsWithinDiscovery(Vector3 ship, Vector3 point) {
            if (_contractDefinitionLookup.TryGetContract(_activeContractModel.ContractId, out ContractDefinition contract) == false)
                return false;

            Vector2 offset = new(ship.x - point.x, ship.z - point.z);
            return offset.sqrMagnitude <= contract.DiscoveryRadius * contract.DiscoveryRadius;
        }
    }
}
