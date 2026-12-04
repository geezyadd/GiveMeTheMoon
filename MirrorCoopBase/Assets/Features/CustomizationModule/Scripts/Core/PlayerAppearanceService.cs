using Features.CustomizationModule.Data.Generated;
using Features.CustomizationModule.Scripts.Configurations;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    // The server's answer to a client's colour change: the colours are made valid and written as the player's pick.
    public sealed class PlayerAppearanceService : IPlayerAppearanceService {
        private readonly IAppearanceColorRule _appearanceColorRule;
        private readonly CustomizationPaletteConfiguration _customizationPaletteConfiguration;

        public PlayerAppearanceService(
            IAppearanceColorRule appearanceColorRule,
            CustomizationPaletteConfiguration customizationPaletteConfiguration) {
            _appearanceColorRule = appearanceColorRule;
            _customizationPaletteConfiguration = customizationPaletteConfiguration;
        }

        public void ServerChangeColors(IPlayerAppearanceWriter writer, Color skin, Color suit) =>
            writer.ServerSetState(new PlayerAppearanceState {
                SkinColor = _appearanceColorRule.Sanitize(skin, _customizationPaletteConfiguration.DefaultSkinColor),
                SuitColor = _appearanceColorRule.Sanitize(suit, _customizationPaletteConfiguration.DefaultSuitColor),
                IsChosen = true
            });
    }
}
