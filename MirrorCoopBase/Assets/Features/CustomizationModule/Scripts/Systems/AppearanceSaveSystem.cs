using System;
using Features.CustomizationModule.Scripts.Configurations;
using Features.CustomizationModule.Scripts.Core;
using Features.CustomizationModule.Scripts.Saving;
using Zenject;

namespace Features.CustomizationModule.Scripts.Systems {
    // At startup puts the saved pick (or the palette defaults for a fresh profile) into the local appearance model;
    // saves the pick when the customization window closes with a change, and once more at shutdown.
    public sealed class AppearanceSaveSystem : IInitializable, IDisposable {
        private readonly IAppearanceSaveService _appearanceSaveService;
        private readonly IAppearanceColorRule _appearanceColorRule;
        private readonly CustomizationPaletteConfiguration _customizationPaletteConfiguration;
        private readonly LocalAppearanceModel _localAppearanceModel;
        private readonly CustomizationWindowModel _customizationWindowModel;

        private AppearanceColors _savedColors;

        public AppearanceSaveSystem(
            IAppearanceSaveService appearanceSaveService,
            IAppearanceColorRule appearanceColorRule,
            CustomizationPaletteConfiguration customizationPaletteConfiguration,
            LocalAppearanceModel localAppearanceModel,
            CustomizationWindowModel customizationWindowModel) {
            _appearanceSaveService = appearanceSaveService;
            _appearanceColorRule = appearanceColorRule;
            _customizationPaletteConfiguration = customizationPaletteConfiguration;
            _localAppearanceModel = localAppearanceModel;
            _customizationWindowModel = customizationWindowModel;
        }

        public void Initialize() {
            _savedColors = LoadOrDefault();
            _localAppearanceModel.SetColors(_savedColors);
            _customizationWindowModel.OnOpenChanged += OnWindowOpenChanged;
        }

        public void Dispose() {
            _customizationWindowModel.OnOpenChanged -= OnWindowOpenChanged;
            SaveIfChanged();
        }

        private AppearanceColors LoadOrDefault() {
            AppearanceColors defaults = new(
                _customizationPaletteConfiguration.DefaultSkinColor,
                _customizationPaletteConfiguration.DefaultSuitColor);
            if (_appearanceSaveService.TryLoad(out AppearanceColors saved) == false)
                return defaults;

            return new AppearanceColors(
                _appearanceColorRule.Sanitize(saved.Skin, defaults.Skin),
                _appearanceColorRule.Sanitize(saved.Suit, defaults.Suit));
        }

        private void SaveIfChanged() {
            AppearanceColors colors = _localAppearanceModel.Colors;
            if (colors.Equals(_savedColors))
                return;

            _appearanceSaveService.Save(colors);
            _savedColors = colors;
        }

        private void OnWindowOpenChanged() {
            if (_customizationWindowModel.IsOpen == false)
                SaveIfChanged();
        }
    }
}
