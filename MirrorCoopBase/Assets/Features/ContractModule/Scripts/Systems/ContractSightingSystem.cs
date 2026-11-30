using System.Collections.Generic;
using Features.CameraModule.Contracts;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Data.Generated;
using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Systems {
    // The local player, every frame: while a point waits to be found by its constellation and the sky does not show
    // that constellation's lines yet, looking at it (the view's middle within the sight angle of the constellation's
    // middle, as the sky is turned now) for the sight time asks the server to show its lines. Looking away starts over.
    // Within the beckon angle its stars pulse (ConstellationBeckonModel), stronger the nearer the view comes.
    public sealed class ContractSightingSystem : ITickable {
        private readonly IReadOnlyActiveContractModel _activeContractModel;
        private readonly IReadOnlyConstellationSkyModel _constellationSkyModel;
        private readonly IContractConstellations _contractConstellations;
        private readonly ConstellationSkyYawModel _constellationSkyYawModel;
        private readonly ILocalViewDirectionSource _localViewDirectionSource;
        private readonly ContractSightingRequests _contractSightingRequests;
        private readonly ContractSkyConfiguration _contractSkyConfiguration;
        private readonly ConstellationBeckonModel _constellationBeckonModel;

        private string _watched;
        private float _seconds;
        private bool _isSent;

        public ContractSightingSystem(IReadOnlyActiveContractModel activeContractModel, IReadOnlyConstellationSkyModel constellationSkyModel,
                                      IContractConstellations contractConstellations, ConstellationSkyYawModel constellationSkyYawModel,
                                      ILocalViewDirectionSource localViewDirectionSource, ContractSightingRequests contractSightingRequests,
                                      ContractSkyConfiguration contractSkyConfiguration, ConstellationBeckonModel constellationBeckonModel) {
            _activeContractModel = activeContractModel;
            _constellationSkyModel = constellationSkyModel;
            _contractConstellations = contractConstellations;
            _constellationSkyYawModel = constellationSkyYawModel;
            _localViewDirectionSource = localViewDirectionSource;
            _contractSightingRequests = contractSightingRequests;
            _contractSkyConfiguration = contractSkyConfiguration;
            _constellationBeckonModel = constellationBeckonModel;
        }

        public void Tick() {
            string sought = FindSought();
            if (sought != _watched) {
                _watched = sought;
                _seconds = 0f;
                _isSent = false;
            }

            if (sought == null || _isSent) {
                _constellationBeckonModel.Set(null, 0f);
                return;
            }

            float angle = ViewAngleTo(sought);
            _constellationBeckonModel.Set(sought, ContractSkyGuideRule.BeckonStrength(angle, _contractSkyConfiguration.BeckonAngleDegrees,
                _contractSkyConfiguration.SightAngleDegrees));
            _seconds = angle <= _contractSkyConfiguration.SightAngleDegrees ? _seconds + Time.deltaTime : 0f;
            if (_seconds < _contractSkyConfiguration.SightSeconds)
                return;

            _isSent = true;
            _contractSightingRequests.RequestSighted(sought);
        }

        // The constellation of a point found by it, while the sky does not show its lines yet.
        private string FindSought() {
            if (_activeContractModel.IsAvailable == false || _constellationSkyModel.IsAvailable == false)
                return null;

            IReadOnlyList<ContractPoiState> states = _activeContractModel.PoiStates;
            for (int i = 0; i < states.Count; i++) {
                string constellation = states[i].ConstellationId;
                bool isSought = states[i].Status == ContractPoiStatus.Hinted && string.IsNullOrEmpty(constellation) == false;
                if (isSought && _constellationSkyModel.ConstellationId != constellation)
                    return constellation;
            }

            return null;
        }

        // Degrees between the view's middle and the constellation's middle as the sky is turned now (180: unknown).
        private float ViewAngleTo(string constellationId) {
            const float NOT_SEEN = 180f;
            if (_contractConstellations.TryGetDirection(constellationId, out Vector3 painted) == false)
                return NOT_SEEN;

            Vector3 direction = ContractSkyGuideRule.Turn(painted, _constellationSkyYawModel.YawDegrees);
            Vector3 view;
            try {
                view = _localViewDirectionSource.Forward;
            } catch (System.NullReferenceException) {
                return NOT_SEEN;
            }

            return Vector3.Angle(view, direction);
        }
    }
}
