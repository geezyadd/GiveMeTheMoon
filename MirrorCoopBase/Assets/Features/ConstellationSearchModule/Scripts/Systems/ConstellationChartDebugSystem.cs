#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Data;
using Features.DebugModule.Contracts;
using Zenject;

namespace Features.ConstellationSearchModule.Scripts.Systems {
    // Debug only: the debug window's "Hint chart" section, one button per catalog constellation that lays its chart over
    // this player's screen as a held hint does (to line it up with the sky, in the lobby too), and "Hide chart". Local:
    // nothing is sent. Taking or dropping a hint, or a search, replaces it.
    public sealed class ConstellationChartDebugSystem : IInitializable, IDisposable {
        private const string SHOW_DESCRIPTION_FORMAT = "Lays the chart of {0} over your screen at the sky's scale, as when you hold a hint naming it. Only you see it.";
        private const string HIDE_LABEL = "Hide chart";
        private const string HIDE_DESCRIPTION = "Takes the hint chart off your screen.";
        private const string NOTHING_SHOWN_REASON = "No chart is shown.";

        private readonly ConstellationChartModel _constellationChartModel;
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly List<IDisposable> _registrations = new();

        public ConstellationChartDebugSystem(ConstellationChartModel constellationChartModel, ConstellationCatalog constellationCatalog,
                                            IDebugActionRegistry debugActionRegistry) {
            _constellationChartModel = constellationChartModel;
            _constellationCatalog = constellationCatalog;
            _debugActionRegistry = debugActionRegistry;
        }

        public void Initialize() {
            foreach (ConstellationDefinition constellation in _constellationCatalog.Constellations)
                RegisterShow(constellation);
            _registrations.Add(_debugActionRegistry.Register(new DebugActionDefinition(DebugSections.HINT_CHART, HIDE_LABEL, HIDE_DESCRIPTION, ReadHideUnavailableReason, () => _constellationChartModel.Set(null))));
        }

        public void Dispose() {
            foreach (IDisposable registration in _registrations)
                registration.Dispose();
            _registrations.Clear();
        }

        private void RegisterShow(ConstellationDefinition constellation) {
            string description = string.Format(SHOW_DESCRIPTION_FORMAT, constellation.DisplayName);
            _registrations.Add(_debugActionRegistry.Register(new DebugActionDefinition(DebugSections.HINT_CHART, constellation.DisplayName, description, ReadShowUnavailableReason, () => _constellationChartModel.Set(constellation.Id))));
        }

        private static string ReadShowUnavailableReason() =>
            null;

        private string ReadHideUnavailableReason() =>
            _constellationChartModel.ConstellationId != null ? null : NOTHING_SHOWN_REASON;
    }
}
#endif
