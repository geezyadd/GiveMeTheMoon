namespace Features.ConstellationModule.Scripts.Core {
    public interface IConstellationChartBuilder {
        // A star chart of the constellation as a camera looking at its middle with no roll sees it: its lines and its
        // stars on two transparent square textures of the same size, the middle at the centre, with the chart's angular size so it can be
        // laid over the sky one to one; pixelsPerTangent (screen pixels per unit of view tangent: half the screen
        // height / tan(half the vertical view angle)) sizes the texture to one texel per screen pixel. False for an id
        // outside the catalog. The caller destroys the textures.
        public bool TryBuild(string constellationId, float pixelsPerTangent, out ConstellationChart chart);
    }
}
