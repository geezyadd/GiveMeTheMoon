#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Features.DiveModule.Cracking;
using Zenject;

namespace Features.DiveModule.Debugging {
    // Debug only: the debug window's "Cracks open in jumps" checkbox, to compare the two ways cracks open. For this peer only.
    public sealed class DiveCrackStepsDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Cracks open in jumps";
        private const string DESCRIPTION = "On: the cracks of every rock and the veins open in sudden jumps with a flash. Off: smoothly with the damage. A rock takes it at its next hit. For you only.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DiveCrackSteps _steps;

        private IDisposable _registration;

        public DiveCrackStepsDebugSystem(IDebugActionRegistry debugActionRegistry, DiveCrackSteps steps) {
            _debugActionRegistry = debugActionRegistry;
            _steps = steps;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.FLIGHT, LABEL, DESCRIPTION,
                ReadUnavailableReason, () => _steps.IsOn, isOn => _steps.IsOn = isOn));

        public void Dispose() =>
            _registration.Dispose();

        private static string ReadUnavailableReason() =>
            null;
    }
}
#endif
