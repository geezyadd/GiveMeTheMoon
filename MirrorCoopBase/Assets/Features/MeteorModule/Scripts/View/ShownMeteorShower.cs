using Features.MeteorModule.Scripts.Core;

namespace Features.MeteorModule.Scripts.View {
    // A shower this peer shows: its data, its trail look and the views now standing for its meteors.
    public sealed class ShownMeteorShower {
        public MeteorShower Shower { get; }
        public int TrailIndex { get; }
        public MeteorView[] Views { get; }

        public ShownMeteorShower(MeteorShower shower, int trailIndex) {
            Shower = shower;
            TrailIndex = trailIndex;
            Views = new MeteorView[shower.Count];
        }
    }
}
