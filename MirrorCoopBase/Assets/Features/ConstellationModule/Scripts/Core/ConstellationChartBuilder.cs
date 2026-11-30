using System.Collections.Generic;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Definitions;
using UnityEngine;

namespace Features.ConstellationModule.Scripts.Core {
    // Draws a constellation's chart from its data, as a camera looking at the figure's middle with the world's up on
    // top sees it (a gnomonic projection, the same as the camera's, centred on the middle with a margin): the lines on
    // one texture, the stars (a brighter star a bigger dot) on another so they can pulse on their own. Built at the
    // screen's pixels per tangent, so it is drawn one texel per screen pixel and its marks keep their pixel size. A turn
    // of the sky about the vertical does not change that view, so the chart laid over the screen at its angular size
    // matches the sky. No art: every catalog constellation gets its chart.
    public sealed class ConstellationChartBuilder : IConstellationChartBuilder {
        private const float MARGIN_SHARE = 0.12f;
        private const float MIN_SPAN = 0.0001f;
        private const int MIN_SIZE = 16;
        private const int MAX_SIZE = 4096;
        private const float LINE_WIDTH_PIXELS = 2f;
        private const float STAR_RADIUS_PIXELS = 2.5f;
        private const float BRIGHT_STAR_EXTRA_PIXELS = 2.5f;
        private const float FAINTEST_MAGNITUDE = 5f;

        private static readonly Color LINE_COLOR = new(0.55f, 0.75f, 1f, 0.85f);
        private static readonly Color STAR_COLOR = new(1f, 0.97f, 0.88f, 1f);

        private readonly ConstellationCatalog _constellationCatalog;
        private readonly CelestialSkyFrameConfiguration _celestialSkyFrameConfiguration;

        public ConstellationChartBuilder(ConstellationCatalog constellationCatalog, CelestialSkyFrameConfiguration celestialSkyFrameConfiguration) {
            _constellationCatalog = constellationCatalog;
            _celestialSkyFrameConfiguration = celestialSkyFrameConfiguration;
        }

        public bool TryBuild(string constellationId, float pixelsPerTangent, out ConstellationChart chart) {
            chart = default;
            if (_constellationCatalog.TryFindIndex(constellationId, out int index) == false)
                return false;

            ConstellationDefinition constellation = _constellationCatalog.Constellations[index];
            List<Vector2> points = Project(constellation);
            float halfSideTangent = HalfSideTangent(points);
            int size = Mathf.Clamp(Mathf.CeilToInt(2f * halfSideTangent * pixelsPerTangent), MIN_SIZE, MAX_SIZE);
            PlaceInto(points, size, halfSideTangent);
            Color[] linePixels = new Color[size * size];
            foreach (ConstellationLine line in constellation.Lines)
                DrawLine(linePixels, size, points[line.FromStar], points[line.ToStar], LINE_WIDTH_PIXELS, LINE_COLOR);

            Color[] starPixels = new Color[size * size];
            for (int i = 0; i < points.Count; i++) {
                float brightness = Mathf.Clamp01((FAINTEST_MAGNITUDE - constellation.Stars[i].Magnitude) / FAINTEST_MAGNITUDE);
                float radius = STAR_RADIUS_PIXELS + BRIGHT_STAR_EXTRA_PIXELS * brightness;
                DrawDisc(starPixels, size, points[i], radius, STAR_COLOR);
            }

            chart = new ConstellationChart(ToTexture(linePixels, size, "Chart lines " + constellation.Id), ToTexture(starPixels, size, "Chart stars " + constellation.Id),
                halfSideTangent);
            return true;
        }

        private static Texture2D ToTexture(Color[] pixels, int size, string name) {
            Texture2D texture = new(size, size, TextureFormat.RGBA32, false) { name = name, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private List<Vector2> Project(ConstellationDefinition constellation) {
            Quaternion toWorld = _celestialSkyFrameConfiguration.CelestialToWorld;
            Vector3 forward = toWorld * constellation.CelestialMiddle;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            Vector3 up = Vector3.Cross(forward, right);
            List<Vector2> points = new();
            foreach (ConstellationStar star in constellation.Stars) {
                Vector3 direction = toWorld * star.CelestialDirection;
                float depth = Mathf.Max(Vector3.Dot(direction, forward), MIN_SPAN);
                points.Add(new Vector2(Vector3.Dot(direction, right) / depth, Vector3.Dot(direction, up) / depth));
            }

            return points;
        }

        // Half the chart's side: the farthest star from the middle (0, 0) on either axis, inside the margin.
        private static float HalfSideTangent(List<Vector2> points) {
            float reach = MIN_SPAN;
            foreach (Vector2 point in points)
                reach = Mathf.Max(reach, Mathf.Abs(point.x), Mathf.Abs(point.y));

            return reach / (1f - 2f * MARGIN_SHARE);
        }

        // Into texture pixels, the same factor on both axes, the middle at the centre.
        private static void PlaceInto(List<Vector2> points, int size, float halfSideTangent) {
            float scale = size * 0.5f / halfSideTangent;
            for (int i = 0; i < points.Count; i++)
                points[i] = points[i] * scale + Vector2.one * (size * 0.5f);
        }

        private static void DrawLine(Color[] pixels, int size, Vector2 from, Vector2 to, float width, Color color) {
            float length = Vector2.Distance(from, to);
            int steps = Mathf.Max(1, Mathf.CeilToInt(length));
            for (int i = 0; i <= steps; i++)
                DrawDisc(pixels, size, Vector2.Lerp(from, to, i / (float)steps), width * 0.5f, color);
        }

        private static void DrawDisc(Color[] pixels, int size, Vector2 centre, float radius, Color color) {
            int minX = Mathf.Max(0, Mathf.FloorToInt(centre.x - radius - 1f));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(centre.x + radius + 1f));
            int minY = Mathf.Max(0, Mathf.FloorToInt(centre.y - radius - 1f));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(centre.y + radius + 1f));
            for (int y = minY; y <= maxY; y++) {
                for (int x = minX; x <= maxX; x++) {
                    float coverage = Mathf.Clamp01(radius + 0.5f - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), centre));
                    if (coverage <= 0f)
                        continue;

                    int pixel = y * size + x;
                    Color blended = Color.Lerp(pixels[pixel], color, coverage * color.a);
                    blended.a = Mathf.Max(pixels[pixel].a, coverage * color.a);
                    pixels[pixel] = blended;
                }
            }
        }
    }
}
