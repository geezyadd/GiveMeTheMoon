using System;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Data.Generated;
using Features.ConstellationSearchModule.Scripts.Configurations;
using UnityEngine;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Systems {
    // Every peer: while the player observes the sky, the sought constellation's chart is on their screen. Once it is found the
    // chart stays for the hold, so the players see they found it, and then goes off; a new search or the end of the
    // search does not wait for the hold. Writes the chart only when the search's own wish changes.
    public sealed class ConstellationSearchChartSystem : IInitializable, IDisposable, ITickable {
        private readonly IReadOnlyConstellationSearchModel _constellationSearchModel;
        private readonly ConstellationChartModel _constellationChartModel;
        private readonly ConstellationSearchConfiguration _constellationSearchConfiguration;
        private readonly ConstellationObservationModel _constellationObservationModel;

        private string _chart;
        private bool _isHeld;
        private float _holdSecondsLeft;

        public ConstellationSearchChartSystem(IReadOnlyConstellationSearchModel constellationSearchModel, ConstellationChartModel constellationChartModel,
                                              ConstellationSearchConfiguration constellationSearchConfiguration,
                                              ConstellationObservationModel constellationObservationModel) {
            _constellationSearchModel = constellationSearchModel;
            _constellationChartModel = constellationChartModel;
            _constellationSearchConfiguration = constellationSearchConfiguration;
            _constellationObservationModel = constellationObservationModel;
        }

        public void Initialize() {
            _constellationSearchModel.OnChanged += Refresh;
            _constellationObservationModel.OnChanged += Refresh;
            Refresh();
        }

        public void Dispose() {
            _constellationSearchModel.OnChanged -= Refresh;
            _constellationObservationModel.OnChanged -= Refresh;
        }

        public void Tick() =>
            Advance(Time.deltaTime);

        public void Advance(float seconds) {
            if (_isHeld == false)
                return;

            _holdSecondsLeft -= seconds;
            if (_holdSecondsLeft <= 0f)
                SetChart(null);
        }

        private void Refresh() {
            if (_constellationObservationModel.IsObserving == false)
                SetChart(null);
            else if (IsChartFound())
                Hold();
            else
                SetChart(IsIn(ConstellationSearchPhase.Searching) ? _constellationSearchModel.ConstellationId : null);
        }

        // A player who joins or starts to observe after the find has no chart, so nothing is held for them.
        private bool IsChartFound() =>
            _chart != null && IsIn(ConstellationSearchPhase.Found) && _constellationSearchModel.ConstellationId == _chart;

        private bool IsIn(ConstellationSearchPhase phase) =>
            _constellationSearchModel.IsAvailable && _constellationSearchModel.Phase == phase;

        private void Hold() {
            if (_isHeld)
                return;

            _isHeld = true;
            _holdSecondsLeft = _constellationSearchConfiguration.FoundHoldSeconds;
        }

        private void SetChart(string constellationId) {
            _isHeld = false;
            if (constellationId == _chart)
                return;

            _chart = constellationId;
            _constellationChartModel.Set(constellationId);
        }
    }
}
