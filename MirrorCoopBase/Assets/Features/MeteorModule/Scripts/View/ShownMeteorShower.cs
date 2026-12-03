using Features.MeteorModule.Scripts.Core;

namespace Features.MeteorModule.Scripts.View {
    // A shower this peer shows: its data and the views now standing for its meteors and its warning.
    public sealed class ShownMeteorShower {
        public MeteorShower Shower { get; }
        public MeteorView[] Views { get; }
        public double LastLaunchTime { get; }
        public MeteorWarningView Warning { get; set; }

        public ShownMeteorShower(MeteorShower shower) {
            Shower = shower;
            Views = new MeteorView[shower.Count];
            LastLaunchTime = shower.LastLaunchTime;
        }
    }
}
