using Features.CustomizationModule.Scripts.Core;

namespace Features.CustomizationModule.Scripts.Saving {
    public interface IAppearanceSaveService {
        public bool TryLoad(out AppearanceColors colors);
        public void Save(AppearanceColors colors);
    }
}
