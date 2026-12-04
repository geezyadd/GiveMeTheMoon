using Features.CustomizationModule.Scripts.Core;
using Features.CustomizationModule.Scripts.Saving;

namespace Features.CustomizationModule.Editor.Tests {
    public sealed class RecordingAppearanceSaveService : IAppearanceSaveService {
        private readonly bool _hasSave;
        private readonly AppearanceColors _saved;

        public RecordingAppearanceSaveService(bool hasSave, AppearanceColors saved) {
            _hasSave = hasSave;
            _saved = saved;
        }

        public int SaveCount { get; private set; }
        public AppearanceColors LastSaved { get; private set; }

        public bool TryLoad(out AppearanceColors colors) {
            colors = _saved;
            return _hasSave;
        }

        public void Save(AppearanceColors colors) {
            LastSaved = colors;
            SaveCount++;
        }
    }
}
