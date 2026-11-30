using System;
using System.Collections.Generic;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Scripts.Configurations;
using Features.ConstellationSearchModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Course {
    // Runs a list on the searches of IConstellationSearchService: a found constellation plays its whole reveal and
    // stays lit for a pause, then the next one's search begins (which fades it out); after the last one the course is
    // complete. It ends by itself when the map it runs on is gone.
    public sealed class ConstellationCourseService : IConstellationCourseService, IInitializable, IDisposable, ITickable {
        private readonly IConstellationSearchService _constellationSearchService;
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly ConstellationSearchConfiguration _constellationSearchConfiguration;
        private readonly IConstellationRevealTimelineFactory _constellationRevealTimelineFactory;
        private readonly List<string> _constellationIds = new();

        private int _step;
        private bool _isFound;
        private float _secondsToNext;

        public bool IsRunning { get; private set; }

        public event Action OnServerCompleted;

        public ConstellationCourseService(IConstellationSearchService constellationSearchService, ConstellationCatalog constellationCatalog,
                                          ConstellationSearchConfiguration constellationSearchConfiguration,
                                          IConstellationRevealTimelineFactory constellationRevealTimelineFactory) {
            _constellationSearchService = constellationSearchService;
            _constellationCatalog = constellationCatalog;
            _constellationSearchConfiguration = constellationSearchConfiguration;
            _constellationRevealTimelineFactory = constellationRevealTimelineFactory;
        }

        public void Initialize() =>
            _constellationSearchService.OnServerFound += OnFound;

        public void Dispose() =>
            _constellationSearchService.OnServerFound -= OnFound;

        public void Tick() =>
            Advance(Time.deltaTime);

        public bool ServerStart(IReadOnlyList<string> constellationIds) {
            if (IsRunning || constellationIds.Count == 0 || _constellationSearchService.IsReady == false)
                return false;

            _constellationIds.Clear();
            _constellationIds.AddRange(constellationIds);
            IsRunning = true;
            Begin(0);
            return true;
        }

        public void ServerStop() {
            if (IsRunning == false)
                return;

            IsRunning = false;
            _constellationSearchService.ServerEnd();
        }

        public void Advance(float seconds) {
            if (IsRunning == false)
                return;

            if (_constellationSearchService.IsReady == false) {
                ServerStop();
                return;
            }

            if (_isFound == false)
                return;

            _secondsToNext -= seconds;
            if (_secondsToNext > 0f)
                return;

            if (_step + 1 < _constellationIds.Count)
                Begin(_step + 1);
            else
                Complete();
        }

        private void Begin(int step) {
            _step = step;
            _isFound = false;
            _constellationSearchService.ServerBegin(_constellationIds[step]);
        }

        private void Complete() {
            ServerStop();
            OnServerCompleted?.Invoke();
        }

        private void OnFound(string constellationId) {
            if (IsRunning == false)
                return;

            _isFound = true;
            _secondsToNext = _constellationSearchConfiguration.FoundRevealDelaySeconds + GetRevealSeconds(constellationId)
                + _constellationSearchConfiguration.AfterRevealSeconds;
        }

        private float GetRevealSeconds(string constellationId) =>
            _constellationCatalog.TryFindIndex(constellationId, out int index)
                ? _constellationRevealTimelineFactory.Create(_constellationCatalog.Constellations[index]).DurationSeconds
                : 0f;
    }
}
