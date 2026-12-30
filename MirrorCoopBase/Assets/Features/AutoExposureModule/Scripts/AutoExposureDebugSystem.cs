#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Zenject;

namespace Features.AutoExposureModule {
    // Debug only: the debug window's "Auto exposure" checkbox. For this peer only.
    public sealed class AutoExposureDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Auto exposure";
        private const string DESCRIPTION = "On: the view gets used to the light like an eye, darker when you look into the light, lighter in the dark. For you only.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly AutoExposureModel _model;

        private IDisposable _registration;

        public AutoExposureDebugSystem(IDebugActionRegistry debugActionRegistry, AutoExposureModel model) {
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
