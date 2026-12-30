#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Zenject;

namespace Features.RockFocusModule {
    // Debug only: the debug window's "Rock focus" checkbox. For this peer only.
    public sealed class RockFocusDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Rock focus";
        private const string DESCRIPTION = "On: while you drill the rock you stand on, what is behind it is blurred. For you only.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly RockFocusModel _model;

        private IDisposable _registration;

        public RockFocusDebugSystem(IDebugActionRegistry debugActionRegistry, RockFocusModel model) {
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
