using Features.CustomizationModule.Data.Generated;

namespace Features.CustomizationModule.Scripts.Core {
    // The server side of a player's appearance bridge: the only way the appearance model is written.
    public interface IPlayerAppearanceWriter {
        public void ServerSetState(PlayerAppearanceState value);
    }
}
