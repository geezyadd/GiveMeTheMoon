using Features.MeteorModule.Scripts.Core;

namespace Features.MeteorModule.Scripts.View {
    // A shower this peer shows: its data and the views now standing for its meteors.
    public sealed class ShownMeteorShower {
        public MeteorShower Shower { get; }
        public MeteorView[] Views { get; }

        public ShownMeteorShower(MeteorShower shower) {
            Shower = shower;
            Views = new MeteorView[shower.Count];
        }
    }
}
