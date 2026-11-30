namespace Features.ConstellationModule.Data {
    // Local, this peer: a constellation whose stars pulse to draw the eye (the one a contract asks to find, when the
    // view comes near it), and how strongly (0: not at all, 1: full). Null id: none.
    public sealed class ConstellationBeckonModel {
        public string ConstellationId { get; private set; }
        public float Strength { get; private set; }

        public void Set(string constellationId, float strength) {
            ConstellationId = constellationId;
            Strength = constellationId == null ? 0f : strength;
        }
    }
}
