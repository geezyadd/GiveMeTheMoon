using System.Collections.Generic;
using Features.CustomizationModule.Scripts.Configurations;
using Features.CustomizationModule.Scripts.Core;
using Features.CustomizationModule.Scripts.Steam;
using Features.MvpModule;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.UI {
    // Shows the palettes and the local pick; a swatch or a slider changes the pick, close closes the window.
    public sealed class CustomizationPresenter : PresenterBehaviour<CustomizationViewBase> {
        private readonly CustomizationPaletteConfiguration _customizationPaletteConfiguration;
        private readonly IPaletteSwatchService _paletteSwatchService;
        private readonly LocalAppearanceModel _localAppearanceModel;
        private readonly CustomizationWindowModel _customizationWindowModel;
        private readonly ISteamAvatarService _steamAvatarService;

        private ulong _portraitSteamId;

        public CustomizationPresenter(
            CustomizationPaletteConfiguration customizationPaletteConfiguration,
            IPaletteSwatchService paletteSwatchService,
            LocalAppearanceModel localAppearanceModel,
            CustomizationWindowModel customizationWindowModel,
            ISteamAvatarService steamAvatarService) {
            _customizationPaletteConfiguration = customizationPaletteConfiguration;
            _paletteSwatchService = paletteSwatchService;
            _localAppearanceModel = localAppearanceModel;
            _customizationWindowModel = customizationWindowModel;
            _steamAvatarService = steamAvatarService;
        }

        protected override void OnViewSet() {
            View.SetSkinPalette(_customizationPaletteConfiguration.SkinColors);
            View.SetSuitPalette(_customizationPaletteConfiguration.SuitColors);
            View.OnSkinSwatchClicked += OnSkinSwatchClicked;
            View.OnSuitSwatchClicked += OnSuitSwatchClicked;
            View.OnSkinCustomColorChanged += OnSkinCustomColorChanged;
            View.OnSuitCustomColorChanged += OnSuitCustomColorChanged;
            View.OnCloseClicked += OnCloseClicked;
            _localAppearanceModel.OnChanged += OnAppearanceChanged;
            OnAppearanceChanged();
            RequestPortrait();
        }

        protected override void OnDisposed() {
            View.OnSkinSwatchClicked -= OnSkinSwatchClicked;
            View.OnSuitSwatchClicked -= OnSuitSwatchClicked;
            View.OnSkinCustomColorChanged -= OnSkinCustomColorChanged;
            View.OnSuitCustomColorChanged -= OnSuitCustomColorChanged;
            View.OnCloseClicked -= OnCloseClicked;
            _localAppearanceModel.OnChanged -= OnAppearanceChanged;
            if (_portraitSteamId != 0)
                _steamAvatarService.Cancel(_portraitSteamId, View.ShowPortrait);
        }

        // The player's own Steam avatar on the preview's chest, as the other players see it; none without Steam.
        private void RequestPortrait() {
            if (_steamAvatarService.TryGetLocalSteamId(out ulong steamId)
                && _steamAvatarService.Request(steamId, View.ShowPortrait))
                _portraitSteamId = steamId;
        }

        private int FindSwatchIndex(IReadOnlyList<Color> palette, Color color) =>
            _paletteSwatchService.TryFindSwatchIndex(palette, color, out int index) ? index : -1;

        private void OnAppearanceChanged() {
            AppearanceColors colors = _localAppearanceModel.Colors;
            View.ShowSkinChoice(colors.Skin, FindSwatchIndex(_customizationPaletteConfiguration.SkinColors, colors.Skin));
            View.ShowSuitChoice(colors.Suit, FindSwatchIndex(_customizationPaletteConfiguration.SuitColors, colors.Suit));
        }

        private void OnSkinSwatchClicked(int index) =>
            _localAppearanceModel.SetSkinColor(_customizationPaletteConfiguration.SkinColors[index]);

        private void OnSuitSwatchClicked(int index) =>
            _localAppearanceModel.SetSuitColor(_customizationPaletteConfiguration.SuitColors[index]);

        private void OnSkinCustomColorChanged(Color color) =>
            _localAppearanceModel.SetSkinColor(color);

        private void OnSuitCustomColorChanged(Color color) =>
            _localAppearanceModel.SetSuitColor(color);

        private void OnCloseClicked() =>
            _customizationWindowModel.Close();
    }
}
