namespace Features.MvpModule {
    // A HUD window: off the screen while HudVisibilityModel says the HUD is hidden. Only its instance is switched off,
    // so the window stays Showed for whoever opens, shows and hides it, and comes back as it was.
    public abstract class HudWindowBehaviour : FocusableWindowBehaviour {
        private readonly HudVisibilityModel _hudVisibilityModel;

        protected HudWindowBehaviour(
            IWindowsFactory windowsFactory,
            IWindowsComponentsFinderService windowsComponentsFinderService,
            IWindowsService windowsService,
            IFocusablesService focusablesService,
            HudVisibilityModel hudVisibilityModel)
            : base(windowsFactory, windowsComponentsFinderService, windowsService, focusablesService) {
            _hudVisibilityModel = hudVisibilityModel;
        }

        public override void Initialize() {
            base.Initialize();
            _hudVisibilityModel.OnChanged += ApplyVisibility;
        }

        public override void Dispose() {
            _hudVisibilityModel.OnChanged -= ApplyVisibility;
            base.Dispose();
        }

        protected override void OnOpened() =>
            ApplyVisibility();

        protected override void OnShowed() =>
            ApplyVisibility();

        private void ApplyVisibility() {
            if (WindowStatus != WindowStatus.Showed || _windowInstance == null)
                return;

            _windowInstance.SetOpacity(1f - _hudVisibilityModel.Darkness);
            if (_hudVisibilityModel.IsHidden)
                _windowInstance.Hide();
            else
                _windowInstance.Show();
        }
    }
}
