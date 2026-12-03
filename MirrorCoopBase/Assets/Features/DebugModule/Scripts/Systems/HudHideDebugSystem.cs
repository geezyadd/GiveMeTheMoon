using System;
using Features.DebugModule.Contracts;
using Features.MvpModule;
using Zenject;

namespace Features.DebugModule.Scripts.Systems {
    // The debug window's "Hide UI: off / on" toggle: hides the HUD with the crosshair on this peer's screen (for clean
    // shots); the debug window itself stays. A button label cannot change, so the toggle registers again with the label
    // of the new state.
    public sealed class HudHideDebugSystem : IInitializable, IDisposable {
        private const string SHOWN_LABEL = "Hide UI: off";
        private const string HIDDEN_LABEL = "Hide UI: on";
        private const string DESCRIPTION = "Hides the HUD and the crosshair for you only; the debug window stays.";

        private readonly HudVisibilityModel _hudVisibilityModel;
        private readonly IDebugActionRegistry _debugActionRegistry;

        private IDisposable _registration;
        private bool _isHidden;

        public HudHideDebugSystem(HudVisibilityModel hudVisibilityModel, IDebugActionRegistry debugActionRegistry) {
            _hudVisibilityModel = hudVisibilityModel;
            _debugActionRegistry = debugActionRegistry;
        }

        public void Initialize() =>
            Register();

        public void Dispose() {
            _registration.Dispose();
            _hudVisibilityModel.SetHidden(this, false);
        }

        private void Register() {
            string label = _isHidden ? HIDDEN_LABEL : SHOWN_LABEL;
            _registration = _debugActionRegistry.Register(new DebugActionDefinition(DebugSections.VIEW, label, DESCRIPTION, ReadUnavailableReason, Toggle));
        }

        private string ReadUnavailableReason() =>
            null;

        private void Toggle() {
            _isHidden = _isHidden == false;
            _hudVisibilityModel.SetHidden(this, _isHidden);
            _registration.Dispose();
            Register();
        }
    }
}
