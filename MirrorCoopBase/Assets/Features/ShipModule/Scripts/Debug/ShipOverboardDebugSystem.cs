#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.CharacterMovableModule.Scripts.Drift;
using Features.DebugModule.Contracts;
using Zenject;

namespace Features.ShipModule.Scripts.Debug {
    // Debug only, any player, local: the debug window's "Fly with the move keys" checkbox lets this peer's own drifting
    // body fly with the move keys, which the game itself does not allow (CharacterDriftSettings.MoveKeysPush). Off at the start.
    public sealed class ShipOverboardDebugSystem : IInitializable, IDisposable {
        private const string LABEL = "Fly with the move keys";
        private const string DESCRIPTION = "In open space WASD flies you around, fast. Off: only the rope and the backpack move you. This player only.";
        // How much stronger than the configured push the flight is: to get around quickly in a test.
        private const float FLIGHT_SCALE = 10f;

        private readonly IDebugActionRegistry _debugActionRegistry;
        private readonly DriftPushScaleModel _driftPushScaleModel;

        private IDisposable _registration;

        public ShipOverboardDebugSystem(IDebugActionRegistry debugActionRegistry, DriftPushScaleModel driftPushScaleModel) {
            _debugActionRegistry = debugActionRegistry;
            _driftPushScaleModel = driftPushScaleModel;
        }

        public void Initialize() =>
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.FLIGHT, LABEL, DESCRIPTION,
                ReadAlwaysAvailable, ReadIsOn, SetOn));

        public void Dispose() =>
            _registration.Dispose();

        private bool ReadIsOn() =>
            _driftPushScaleModel.IsForcedOn;

        private void SetOn(bool isOn) {
            _driftPushScaleModel.IsForcedOn = isOn;
            _driftPushScaleModel.Scale = isOn ? FLIGHT_SCALE : 1f;
        }

        private static string ReadAlwaysAvailable() =>
            null;
    }
}
#endif
