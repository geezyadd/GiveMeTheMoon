#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using Features.DebugModule.Contracts;
using Features.DirectorModule.Data;
using Features.DirectorModule.Scripts.Configuration;
using Features.DirectorModule.Scripts.Core;
using Features.DirectorModule.Scripts.Systems;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DirectorModule.Scripts.Diagnostics {
    // Debug only, on the host: the director's state in the log, the difficulty knob, the tension, forcing a peak or a
    // relief, starting any card now.
    public sealed class DirectorDebugSystem : IInitializable, IDisposable {
        private const string NOT_HOST_REASON = "Host only.";
        private const string NOT_CRUISING_REASON = "Only while the ship cruises.";
        private const float MAX_DIFFICULTY = 3f;

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DirectorConfiguration _directorConfiguration;
        private readonly DirectorDifficultyModel _directorDifficultyModel;
        private readonly ThreatBudgetRule _threatBudgetRule;
        private readonly TensionModel _tensionModel;
        private readonly DirectorSystem _directorSystem;
        private readonly List<IDisposable> _registrations = new();

        public DirectorDebugSystem(IDebugActionRegistry debugActionRegistry, DirectorConfiguration directorConfiguration,
                                   DirectorDifficultyModel directorDifficultyModel, ThreatBudgetRule threatBudgetRule,
                                   TensionModel tensionModel, DirectorSystem directorSystem) {
            _debugActionRegistry = debugActionRegistry;
            _directorConfiguration = directorConfiguration;
            _directorDifficultyModel = directorDifficultyModel;
            _threatBudgetRule = threatBudgetRule;
            _tensionModel = tensionModel;
            _directorSystem = directorSystem;
        }

        public void Initialize() {
            Register(new DebugActionDefinition(DebugSections.DIRECTOR, "Log state",
                "Logs the tension, the phase, the contract's floor and ceiling, the phase's budget left, the difficulty and the active hold.",
                ReadHostReason, LogState));
            Register(new DebugActionDefinition(DebugSections.DIRECTOR, "Tension", "Sets the crew's tension (0..1) now; it falls again by itself.",
                ReadCruiseReason, new DebugActionValue("tension", 0f, 0f, 1f, () => _tensionModel.Tension), _tensionModel.SetTension));
            Register(new DebugActionDefinition(DebugSections.DIRECTOR, "Difficulty multiplier", "Multiplies every threat budget (1 = as configured).",
                ReadHostReason, new DebugActionValue("x", _directorConfiguration.DifficultyMultiplier, 0f, MAX_DIFFICULTY, () => _threatBudgetRule.Difficulty),
                _directorDifficultyModel.Set));
            Register(new DebugActionDefinition(DebugSections.DIRECTOR, "Force peak", "Starts the peak phase now with its budget.",
                ReadCruiseReason, () => _directorSystem.ForcePhase(TensionPhase.Peak)));
            Register(new DebugActionDefinition(DebugSections.DIRECTOR, "Force relief", "Starts the relief phase now: no threats for a while.",
                ReadCruiseReason, () => _directorSystem.ForcePhase(TensionPhase.Relief)));
            foreach (ThreatDefinition threat in _directorConfiguration.Threats)
                Register(new DebugActionDefinition(DebugSections.DIRECTOR, "Start: " + threat.DisplayName,
                    $"Tension {threat.Tension:0.00}, amount {threat.Amount}; ignores the budget, the phase and the limits.",
                    ReadHostReason, () => _directorSystem.ForceThreat(threat)));
        }

        public void Dispose() {
            foreach (IDisposable registration in _registrations)
                registration.Dispose();

            _registrations.Clear();
        }

        private void Register(DebugActionDefinition action) =>
            _registrations.Add(_debugActionRegistry.Register(action));

        private void LogState() =>
            Debug.Log($"[Director] {(_directorSystem.IsDirecting ? "directing" : "idle (not cruising)")}, phase {_tensionModel.Phase}, " +
                      $"tension {_tensionModel.Tension:0.00}, contract floor {_tensionModel.Floor:0.00}, ceiling {_tensionModel.Ceiling:0.00}, " +
                      $"phase budget left {_directorSystem.PhaseBudgetLeft:0.00}, difficulty x{_threatBudgetRule.Difficulty:0.00}, " +
                      $"hold {_directorSystem.ActiveHoldName ?? "none"}");

        private static string ReadHostReason() =>
            NetworkServer.active ? null : NOT_HOST_REASON;

        private string ReadCruiseReason() =>
            NetworkServer.active == false ? NOT_HOST_REASON : _directorSystem.IsDirecting ? null : NOT_CRUISING_REASON;
    }
}
#endif
