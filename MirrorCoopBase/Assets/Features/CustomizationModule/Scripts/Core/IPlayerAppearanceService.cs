using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    public interface IPlayerAppearanceService {
        public void ServerChangeColors(IPlayerAppearanceWriter writer, Color skin, Color suit);
    }
}
