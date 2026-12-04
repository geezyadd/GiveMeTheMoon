using Features.CustomizationModule.Data.Generated;
using Features.CustomizationModule.Scripts.Core;

namespace Features.CustomizationModule.Editor.Tests {
    public sealed class RecordingAppearanceWriter : IPlayerAppearanceWriter {
        public PlayerAppearanceState LastState { get; private set; }
        public int WriteCount { get; private set; }

        public void ServerSetState(PlayerAppearanceState value) {
            LastState = value;
            WriteCount++;
        }
    }
}
