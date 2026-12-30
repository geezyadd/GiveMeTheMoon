#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Features.DiveModule.Backdrop;
using Zenject;

namespace Features.DiveModule.Debugging {
    // Debug only: the debug window's "Light behind the rocks" checkbox. For this peer only.
    public sealed class DiveBackdropLightDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Light behind the rocks";
        private const string DESCRIPTION = "On: one huge soft light far behind the rocks, which cut long shadows into it. Seen in the menu, the lobby and the dive. For you only.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DiveBackdropLightModel _model;

        private IDisposable _registration;

        public DiveBackdropLightDebugSystem(IDebugActionRegistry debugActionRegistry, DiveBackdropLightModel model) {
            _debugActionRegistry = debugActionRegistry;
            _model = model;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.FLIGHT, LABEL, DESCRIPTION,
                ReadUnavailableReason, () => _model.IsOn, isOn => _model.IsOn = isOn));

        public void Dispose() =>
            _registration.Dispose();

        private static string ReadUnavailableReason() =>
            null;
    }
}
#endif
