using System;
using Features.CustomizationModule.Scripts.Core;
using Features.SavingSystemModule.Contracts;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Saving {
    // Writes the player's pick into its own save file and reads it back from the save service's memory (the files
    // are read once at startup, by SettingsModule's SettingsSaveSystem).
    public sealed class AppearanceSaveService : IAppearanceSaveService {
        public const string SAVE_ID = "customization.appearance";
        public const string SAVE_FILE = "customization";
        private const string UNREADABLE_SAVE_ERROR = "Customization: the saved pick could not be read, the palette defaults are used. {0}";

        private readonly ISaveService _saveService;

        public AppearanceSaveService(ISaveService saveService) =>
            _saveService = saveService;

        public bool TryLoad(out AppearanceColors colors) {
            colors = default;
            AppearanceSaveData data;
            try {
                if (_saveService.TryLoad(SAVE_ID, out data) == false)
                    return false;
            }
            catch (Exception exception) {
                Debug.LogError(string.Format(UNREADABLE_SAVE_ERROR, exception.Message));
                return false;
            }

            if (data?.Skin == null || data.Suit == null)
                return false;

            colors = new AppearanceColors(ToColor(data.Skin), ToColor(data.Suit));
            return true;
        }

        public void Save(AppearanceColors colors) {
            _saveService.Save(SAVE_ID, new AppearanceSaveData { Skin = ToSaved(colors.Skin), Suit = ToSaved(colors.Suit) }, SAVE_FILE);
            _saveService.Commit(SAVE_FILE);
        }

        private static Color ToColor(SavedColor saved) =>
            new(saved.Red, saved.Green, saved.Blue, 1f);

        private static SavedColor ToSaved(Color color) =>
            new() { Red = color.r, Green = color.g, Blue = color.b };
    }
}
