#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using Features.DebugModule.Contracts;
using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using Features.DirectorModule.Scripts.Systems;
using Mirror;
using Zenject;

namespace Features.DirectorModule.Scripts.Diagnostics {
    // Debug only, on the host: the difficulty knob, forcing a peak or a relief, starting any card now.
    public sealed class DirectorDebugSystem : IInitializable, IDisposable {
        private const string SECTION = "Director";
        private const string NOT_HOST_REASON = "Host only.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DirectorConfiguration _directorConfiguration;
        private readonly DirectorDifficultyModel _directorDifficultyModel;
        private readonly DirectorSystem _directorSystem;
        private readonly List<IDisposable> _registrations = new();

        public DirectorDebugSystem(IDebugActionRegistry debugActionRegistry, DirectorConfiguration directorConfiguration,
                                   DirectorDifficultyModel directorDifficultyModel, DirectorSystem directorSystem) {
            _debugActionRegistry = debugActionRegistry;
            _directorConfiguration = directorConfiguration;
            _directorDifficultyModel = directorDifficultyModel;
            _directorSystem = directorSystem;
        }

        public void Initialize() {
            Register(new DebugActionDefinition(SECTION, "Difficulty multiplier", "Multiplies every threat budget (1 = as configured).",
                ReadHostReason, new DebugActionValue("x", _directorConfiguration.DifficultyMultiplier), _directorDifficultyModel.Set));
            Register(new DebugActionDefinition(SECTION, "Force peak", "Start the peak phase now with its budget.",
                ReadHostReason, () => _directorSystem.ForcePhase(DirectorPhase.Peak)));
            Register(new DebugActionDefinition(SECTION, "Force relief", "Start the relief phase now: no threats for a while.",
                ReadHostReason, () => _directorSystem.ForcePhase(DirectorPhase.Relief)));
            foreach (ThreatDefinition threat in _directorConfiguration.Threats)
                Register(new DebugActionDefinition(SECTION, "Start: " + threat.DisplayName, $"Level {threat.ThreatLevel}, amount {threat.Amount}.",
                    ReadHostReason, () => _directorSystem.ForceThreat(threat)));
        }

        public void Dispose() {
            foreach (IDisposable registration in _registrations)
                registration.Dispose();

            _registrations.Clear();
        }

        private void Register(DebugActionDefinition action) =>
            _registrations.Add(_debugActionRegistry.Register(action));

        private static string ReadHostReason() =>
            NetworkServer.active ? null : NOT_HOST_REASON;
    }
}
#endif
