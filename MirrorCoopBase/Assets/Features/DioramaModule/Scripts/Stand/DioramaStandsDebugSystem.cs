#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Mirror;
using Zenject;

namespace Features.DioramaModule.Stand {
    // Debug only: the debug window's "Mini-game televisions" checkbox.
    public sealed class DioramaStandsDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Mini-game televisions";
        private const string DESCRIPTION = "On: the test televisions stand on the trader's platform. The host's checkbox, for the whole crew.";
        private const string NOT_HOST_REASON = "Only the host.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DioramaStandsModel _model;

        private IDisposable _registration;

        public DioramaStandsDebugSystem(IDebugActionRegistry debugActionRegistry, DioramaStandsModel model) {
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
