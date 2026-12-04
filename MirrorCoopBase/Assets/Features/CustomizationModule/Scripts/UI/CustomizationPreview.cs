using Features.CustomizationModule.Scripts.Steam;
using Features.PlayerBodyModule;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.UI {
    // The customization window's hero preview: a bare hero model (no ragdoll, network or physics) with its own camera
    // and light, far from the world. The camera renders into a render texture made here and released on destroy.
    public sealed class CustomizationPreview : MonoBehaviour {
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _turntable;
        [SerializeField] private Renderer[] _renderers = new Renderer[0];
        [SerializeField] private Material _suitMaterial;
        [SerializeField] private Material _bodyMaterial;
        [SerializeField] private Renderer _pictureRenderer;
        [SerializeField] private Material _pictureMaterial;
        [SerializeField] private Rect _pictureUvRect = ChestPicturePainter.HeroPictureUvRect;
        [SerializeField] private Vector2Int _textureSize = new(512, 768);
        [SerializeField] private float _degreesPerPixel = 0.5f;

        private BodyColorPainter _painter;
        private ChestPicturePainter _picturePainter;
        private RenderTexture _texture;

        public RenderTexture Texture => _texture;

        private void Awake() {
            _painter = new BodyColorPainter(_renderers, _suitMaterial, _bodyMaterial);
            _picturePainter = new ChestPicturePainter(_pictureRenderer, _pictureMaterial, _pictureUvRect);
            _texture = new RenderTexture(_textureSize.x, _textureSize.y, 24, RenderTextureFormat.ARGB32) {
                name = "CustomizationPreview",
                antiAliasing = 4
            };
            _camera.targetTexture = _texture;
        }

        private void OnDestroy() {
            _camera.targetTexture = null;
            _texture.Release();
            Destroy(_texture);
        }

        public void Paint(Color skinColor, Color suitColor) =>
            _painter.Paint(suitColor, skinColor);

        public void ShowPortrait(Texture2D portrait) =>
            _picturePainter.Paint(portrait);

        // A horizontal drag in screen pixels turns the hero around its vertical axis.
        public void Turn(float dragPixels) =>
            _turntable.Rotate(Vector3.up, -dragPixels * _degreesPerPixel, Space.World);
    }
}
