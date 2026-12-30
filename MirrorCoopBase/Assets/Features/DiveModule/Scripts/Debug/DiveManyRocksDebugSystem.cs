#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Features.DiveModule.FarRocks;
using Mirror;
using Zenject;

namespace Features.DiveModule.Debugging {
    // Debug only, host: the debug window's "A lot of rocks" checkbox, to see what a field full of rocks costs.
    public sealed class DiveManyRocksDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "A lot of rocks";
        private const string HOST_ONLY_REASON = "Only the host.";
        private const string NO_ROCKS_REASON = "Only in a dive: there are no rocks here.";

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DiveExtraRocks _extraRocks;
        private readonly DiveExtraRocksModel _model;
        private readonly DiveAsteroidFieldConfiguration _configuration;

        private IDisposable _registration;

        public DiveManyRocksDebugSystem(IDebugActionRegistry debugActionRegistry, DiveExtraRocks extraRocks,
            DiveExtraRocksModel model, DiveAsteroidFieldConfiguration configuration) {
            _debugActionRegistry = debugActionRegistry;
            _extraRocks = extraRocks;
            _model = model;
            _configuration = configuration;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.FLIGHT, LABEL,
                $"On: {_configuration.ExtraRocks} more rocks all over the field, for everyone. They pay as usual and are not saved with the run. Off: they are gone.",
                ReadUnavailableReason, () => _model.HasAny, SetOn));

        public void Dispose() =>
            _registration.Dispose();

        private string ReadUnavailableReason() {
            if (NetworkServer.active == false)
                return HOST_ONLY_REASON;

            return _extraRocks.IsReady ? null : NO_ROCKS_REASON;
        }

        private void SetOn(bool isOn) {
            if (isOn == _model.HasAny)
                return;

            if (isOn)
                _extraRocks.ServerAdd();
            else
                _extraRocks.ServerRemove();
        }
    }
}
#endif
