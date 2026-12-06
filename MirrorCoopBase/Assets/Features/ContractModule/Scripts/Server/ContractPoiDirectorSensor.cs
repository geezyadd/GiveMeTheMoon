using System;
using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.DirectorModule.Contracts;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Server {
    // Server: tells the director how many living players are at a point of interest: within a point's calm radius (its
    // zone, the rock clearance and the calm margin) on the ground plane, for any point whose platform stands (open,
    // hinted, done, loaded), on its islands or on the ship stopped near it. The director's configuration holds it in
    // relief meanwhile.
    public sealed class ContractPoiDirectorSensor : IDirectorSensor, IInitializable, IDisposable {
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IPoiVariantLookup _poiVariantLookup;
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly IDirectorSensorRegistry _directorSensorRegistry;
        private IDisposable _registration;

        public ContractPoiDirectorSensor(IReadOnlyActiveContractModel activeContractModel, IPoiVariantLookup poiVariantLookup,
                                         IPlayerBodyRegistry playerBodyRegistry, IDirectorSensorRegistry directorSensorRegistry) {
            _activeContractModel = activeContractModel;
            _poiVariantLookup = poiVariantLookup;
            _playerBodyRegistry = playerBodyRegistry;
            _directorSensorRegistry = directorSensorRegistry;
        }

        public void Initialize() =>
            _registration = _directorSensorRegistry.Register(this);

        public void Dispose() =>
            _registration?.Dispose();

        public void Sample(IDirectorSignalWriter writer) =>
            writer.Add(DirectorSignalIds.PLAYERS_AT_POI, CountPlayersAtPoi());

        private int CountPlayersAtPoi() {
            if (_activeContractModel.IsAvailable == false)
                return 0;

            int count = 0;
            IReadOnlyList<PlayerLifeBody> bodies = _playerBodyRegistry.ServerBodies;
            for (int i = 0; i < bodies.Count; i++) {
                PlayerLifeBody body = bodies[i];
                if (body == null || body.Damageable.IsDead)
                    continue;

                Transform point = body.FollowTarget != null ? body.FollowTarget : body.transform;
                if (IsAtPoi(point.position))
                    count++;
            }

            return count;
        }

        private bool IsAtPoi(Vector3 position) {
            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                ContractPoiState state = states[i];
                if (HasPlatform(state.Status) == false || _poiVariantLookup.TryGetVariant(state.VariantId, out PoiVariantDefinition variant) == false)
                    continue;

                Vector2 offset = new(position.x - state.Position.x, position.z - state.Position.z);
                float radius = variant.DirectorCalmRadius;
                if (offset.sqrMagnitude <= radius * radius)
                    return true;
            }

            return false;
        }

        private static bool HasPlatform(ContractPoiStatus status) =>
            status is ContractPoiStatus.Open or ContractPoiStatus.Hinted or ContractPoiStatus.Done or ContractPoiStatus.Loaded;
    }
}
