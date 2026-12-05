using System;
using Features.CameraModule.Scripts.Models;
using Features.DebugModule.Contracts;
using Zenject;

namespace Features.DebugModule.Scripts.Systems {
    // The debug window's "Free camera: off / on" toggle: the free camera for filming on this peer (CameraModule's
    // FreeCameraSystem flies it once the panel is closed). A button label cannot change, so the toggle registers again
    // with the label of the new state. Every launch starts with it off.
    public sealed class FreeCameraDebugSystem : IInitializable, IDisposable {
        private const string OFF_LABEL = "Free camera: off";
        private const string ON_LABEL = "Free camera: on";
        private const string DESCRIPTION = "Flies the camera on its own for you only: WASD, E up, Q down, Shift faster, " +
                                           "the wheel changes the speed. The player stands still and the HUD is hidden.";

        private readonly FreeCameraModel _freeCameraModel;
        private readonly IDebugActionRegistry _debugActionRegistry;

        private IDisposable _registration;

        public FreeCameraDebugSystem(FreeCameraModel freeCameraModel, IDebugActionRegistry debugActionRegistry) {
            _freeCameraModel = freeCameraModel;
            _debugActionRegistry = debugActionRegistry;
        }

        public void Initialize() =>
            Register();

        public void Dispose() {
            _registration.Dispose();
            _freeCameraModel.IsEnabled = false;
        }

        private void Register() {
            string label = _freeCameraModel.IsEnabled ? ON_LABEL : OFF_LABEL;
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.VIEW, label, DESCRIPTION, ReadUnavailableReason, Toggle));
        }

        private string ReadUnavailableReason() =>
            null;

        private void Toggle() {
            _freeCameraModel.IsEnabled = _freeCameraModel.IsEnabled == false;
            _registration.Dispose();
            Register();
        }
    }
}
