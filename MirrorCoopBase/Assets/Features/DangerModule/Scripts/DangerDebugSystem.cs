#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DangerModule.Data;
using Features.DebugModule.Contracts;
using Zenject;

namespace Features.DangerModule {
    // Debug only: the debug window's "Danger" slider sets the local player's danger. Local: nothing is sent.
    public sealed class DangerDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Set danger";
        private const string DESCRIPTION = "The danger near you, 0 (none) to 1 (the most). Only yours: it changes the music you hear.";
        private const string VALUE_LABEL = "Danger";
        private const float MIN = 0f;
        private const float MAX = 1f;

        private readonly DangerModel _dangerModel;
        private readonly IDebugActionRegistry _debugActionRegistry;

        private IDisposable _registration;

        public DangerDebugSystem(DangerModel dangerModel, IDebugActionRegistry debugActionRegistry) {
            _dangerModel = dangerModel;
            _debugActionRegistry = debugActionRegistry;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.DANGER, LABEL, DESCRIPTION, ReadUnavailableReason,
                new DebugActionValue(VALUE_LABEL, MIN, MIN, MAX, ReadDanger), _dangerModel.SetDanger));

        public void Dispose() =>
            _registration?.Dispose();

        private static string ReadUnavailableReason() =>
            null;

        private float ReadDanger() =>
            _dangerModel.Danger;
    }
}
#endif
