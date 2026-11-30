using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Features.ConstellationSearchModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Systems {
    // The local player, every frame they observe the sky during a search: once their view has stayed lined up with
    // the sought constellation long enough without a break the find is reported, once per search.
    public sealed class ConstellationAimSystem : ITickable {
        private readonly IReadOnlyConstellationSearchModel _constellationSearchModel;
        private readonly IConstellationAimService _constellationAimService;
        private readonly ConstellationSearchRequests _constellationSearchRequests;
        private readonly ConstellationSearchConfiguration _constellationSearchConfiguration;
        private readonly ConstellationObservationModel _constellationObservationModel;

        private string _sought;
        private bool _isReported;
        private bool _wasAligned;
        private float _alignedSeconds;

        public ConstellationAimSystem(IReadOnlyConstellationSearchModel constellationSearchModel, IConstellationAimService constellationAimService,
                                      ConstellationSearchRequests constellationSearchRequests, ConstellationSearchConfiguration constellationSearchConfiguration,
                                      ConstellationObservationModel constellationObservationModel) {
            _constellationSearchModel = constellationSearchModel;
            _constellationAimService = constellationAimService;
            _constellationSearchRequests = constellationSearchRequests;
            _constellationSearchConfiguration = constellationSearchConfiguration;
            _constellationObservationModel = constellationObservationModel;
        }

        public void Tick() =>
            Advance(Time.deltaTime);

        public void Advance(float seconds) {
            bool isSearching = _constellationObservationModel.IsObserving && _constellationSearchModel.IsAvailable
                && _constellationSearchModel.Phase == ConstellationSearchPhase.Searching;
            string sought = isSearching ? _constellationSearchModel.ConstellationId : null;
            if (sought != _sought) {
                _sought = sought;
                _isReported = false;
                _wasAligned = false;
            }

            if (_sought == null || _isReported)
                return;

            // The frame that lines the view up starts the count.
            if (IsAligned(_sought) == false) {
                _wasAligned = false;
                return;
            }

            _alignedSeconds = _wasAligned ? _alignedSeconds + seconds : 0f;
            _wasAligned = true;
            if (_alignedSeconds < _constellationSearchConfiguration.AlignHoldSeconds)
                return;

            _isReported = true;
            _constellationSearchRequests.RequestFound(_sought);
        }

        private bool IsAligned(string constellationId) =>
            _constellationAimService.TryGetViewAngle(constellationId, out float degrees) && degrees <= _constellationSearchConfiguration.AlignAngleDegrees;
    }
}
