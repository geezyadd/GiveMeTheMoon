using UnityEngine;

namespace Features.CustomizationModule.Scripts.Steam {
    // Swaps the base map of the hero's chest picture slot for another texture (a Steam avatar) through a per-slot
    // property block, stretched over the plate's UV rect; Clear brings the authored picture back.
    public sealed class ChestPicturePainter {
        private const string BASE_MAP_PROPERTY = "_BaseMap";
        private const string BASE_MAP_TRANSFORM_PROPERTY = "_BaseMap_ST";

        // The part of Hero_PICTURE the chest plate's UVs cover on Hero_v1.
        public static readonly Rect HeroPictureUvRect = new(0.008f, 0.069f, 0.985f, 0.87f);

        private static readonly int _baseMapId = Shader.PropertyToID(BASE_MAP_PROPERTY);
        private static readonly int _baseMapTransformId = Shader.PropertyToID(BASE_MAP_TRANSFORM_PROPERTY);

        private readonly Renderer _renderer;
        private readonly Material _pictureMaterial;
        private readonly Rect _pictureUvRect;
        private readonly MaterialPropertyBlock _block = new();

        // Make it in Awake or later: Unity refuses a property block made in a MonoBehaviour's field initializer.
        public ChestPicturePainter(Renderer renderer, Material pictureMaterial, Rect pictureUvRect) {
            _renderer = renderer;
            _pictureMaterial = pictureMaterial;
            _pictureUvRect = pictureUvRect;
        }

        public void Paint(Texture2D picture) {
            int slot = FindPictureSlot();
            if (slot < 0)
                return;

            Vector2 scale = new(1f / _pictureUvRect.width, 1f / _pictureUvRect.height);
            Vector2 offset = new(-_pictureUvRect.x * scale.x, -_pictureUvRect.y * scale.y);
            _renderer.GetPropertyBlock(_block, slot);
            _block.SetTexture(_baseMapId, picture);
            _block.SetVector(_baseMapTransformId, new Vector4(scale.x, scale.y, offset.x, offset.y));
            _renderer.SetPropertyBlock(_block, slot);
        }

        public void Clear() {
            int slot = FindPictureSlot();
            if (slot < 0)
                return;

            _block.Clear();
            _renderer.SetPropertyBlock(_block, slot);
        }

        private int FindPictureSlot() {
            Material[] materials = _renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++) {
                if (materials[i] == _pictureMaterial)
                    return i;
            }

            return -1;
        }
    }
}
