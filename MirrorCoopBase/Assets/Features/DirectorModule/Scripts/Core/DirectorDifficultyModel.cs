namespace Features.DirectorModule.Scripts.Core {
    // Server: the difficulty knob in play (starts from the configuration, the debug window turns it). Bound in
    // DataInstaller.
    public sealed class DirectorDifficultyModel {
        public float Multiplier { get; private set; } = -1f;
        public bool IsOverridden => Multiplier >= 0f;

        public void Set(float multiplier) =>
            Multiplier = multiplier < 0f ? 0f : multiplier;
    }
}
