using UnityEngine;

namespace Features.DioramaModule.Editor.Cube {
    // The columns of the palette texture.
    public enum ToyColor { Plate, PalePlate, Groove, Copper, Stone, Sign }

    // The colours of the toy station: blue and pale plates with dark grooves and copper edges. Each is a gradient from its
    // shade to its light.
    public static class ToyPalette {
        private const int COLUMN_PIXELS = 8;
        private const int ROWS = 64;

        private static readonly (Color shade, Color light)[] COLORS = {
            (Hex(0x26356E), Hex(0x5470C4)), (Hex(0x4E6290), Hex(0x9FB6DC)), (Hex(0x0C1030), Hex(0x1C2454)),
            (Hex(0x7A3420), Hex(0xF0A060)), (Hex(0x2A2348), Hex(0x6A5A9C)), (Hex(0xE08A2C), Hex(0xFFD070))
        };

        public static Vector2 GetUv(ToyColor color, float light) =>
            new(((int)color + 0.5f) / COLORS.Length, Mathf.Lerp(0.02f, 0.98f, light));

        public static Texture2D CreateTexture() {
            var texture = new Texture2D(COLORS.Length * COLUMN_PIXELS, ROWS, TextureFormat.RGBA32, false);
            for (int y = 0; y < ROWS; y++)
                for (int x = 0; x < texture.width; x++) {
                    (Color shade, Color light) = COLORS[x / COLUMN_PIXELS];
                    texture.SetPixel(x, y, Color.Lerp(shade, light, y / (ROWS - 1f)));
                }

            texture.Apply();
            return texture;
        }

        private static Color Hex(int rgb) =>
            new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    }
}
