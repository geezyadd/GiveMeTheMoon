#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Mirror;
using Zenject;

namespace Features.NewYearModule {
    // The debug window's "New Year" checkbox.
    public sealed class NewYearDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "New Year";
        private const string DESCRIPTION = "On: a New Year tree at the trader's and hats in place of the caps. The host's checkbox, for the whole crew.";
        private const string NOT_HOST_REASON = "Only the host.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly NewYearModel _model;

        private IDisposable _registration;

        public NewYearDebugSystem(IDebugActionRegistry debugActionRegistry, NewYearModel model) {
            _debugActionRegistry = debugActionRegistry;
            _model = model;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.FLIGHT, LABEL, DESCRIPTION,
                ReadUnavailableReason, () => _model.IsOn, isOn => _model.IsOn = isOn));

        public void Dispose() =>
            _registration.Dispose();

        private static string ReadUnavailableReason() =>
            NetworkServer.active ? null : NOT_HOST_REASON;
    }
}
#endif
