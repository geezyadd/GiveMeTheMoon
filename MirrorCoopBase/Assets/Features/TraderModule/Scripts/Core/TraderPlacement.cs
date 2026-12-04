using System.Collections.Generic;
using Features.FlightFieldModule.Contracts;
using Features.TraderModule.Scripts.Configuration;
using UnityEngine;

namespace Features.TraderModule.Scripts.Core {
    // Server: finds the trader's island a place ahead of the ship clear of the field's rocks, trying random distances
    // in the configured range; false when every try had a rock too close.
    public sealed class TraderPlacement {
        private const float FULL_TURN_DEGREES = 360f;

        private readonly TraderConfiguration _traderConfiguration;
        private readonly TraderPlacementRule _traderPlacementRule;
        private readonly IFieldRockQuery _fieldRockQuery;
        private readonly List<FieldRockDescription> _rocks = new();

        public TraderPlacement(TraderConfiguration traderConfiguration, TraderPlacementRule traderPlacementRule, IFieldRockQuery fieldRockQuery) {
            _traderConfiguration = traderConfiguration;
            _traderPlacementRule = traderPlacementRule;
            _fieldRockQuery = fieldRockQuery;
        }

        public bool TryPlace(Vector3 shipPosition, Vector3 shipForward, out Pose pose) {
            pose = default;
            for (int i = 0; i < _traderConfiguration.PlacementAttempts; i++) {
                Pose candidate = _traderPlacementRule.PlaceAhead(shipPosition, shipForward,
                    Random.Range(_traderConfiguration.MinAheadMeters, _traderConfiguration.MaxAheadMeters),
                    _traderConfiguration.HeightOffsetMeters, Random.Range(0f, FULL_TURN_DEGREES));
                if (IsClearOfRocks(candidate.position) == false)
                    continue;

                pose = candidate;
                return true;
            }

            return false;
        }

        private bool IsClearOfRocks(Vector3 position) {
            _fieldRockQuery.FindInSphere(position, _traderConfiguration.RockClearanceMeters, _rocks);
            return _rocks.Count == 0;
        }
    }
}
