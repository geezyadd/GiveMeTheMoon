using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Features.CustomizationModule.Scripts.UI {
    // Two colour sections (skin, suit), the hero preview and the close button. The preview is spawned while the window
    // is shown, far below the world, and wears the shown choice.
    public sealed class CustomizationView : CustomizationViewBase {
        private static readonly Color _authoredGrey = new(0.9063317f, 0.9063317f, 0.9063317f, 1f);

        [SerializeField] private ColorPickerSection _skinSection;
        [SerializeField] private ColorPickerSection _suitSection;
        [SerializeField] private Button _closeButton;
        [SerializeField] private CustomizationPreview _previewPrefab;
        [SerializeField] private RawImage _previewImage;
        [SerializeField] private PreviewDragArea _previewDragArea;
        [SerializeField] private Vector3 _previewPosition = new(0f, -5000f, 0f);

        private CustomizationPreview _preview;
        private Color _skinColor = _authoredGrey;
        private Color _suitColor = _authoredGrey;
        private Texture2D _portrait;

        protected override void OnEnable() {
            base.OnEnable();
            _skinSection.OnSwatchClicked += InvokeSkinSwatchClicked;
            _suitSection.OnSwatchClicked += InvokeSuitSwatchClicked;
            _skinSection.OnCustomColorChanged += InvokeSkinCustomColorChanged;
            _suitSection.OnCustomColorChanged += InvokeSuitCustomColorChanged;
            _closeButton.onClick.AddListener(InvokeCloseClicked);
            _previewDragArea.OnDragged += OnPreviewDragged;
            SpawnPreview();
        }

        protected override void OnDisable() {
            _skinSection.OnSwatchClicked -= InvokeSkinSwatchClicked;
            _suitSection.OnSwatchClicked -= InvokeSuitSwatchClicked;
            _skinSection.OnCustomColorChanged -= InvokeSkinCustomColorChanged;
            _suitSection.OnCustomColorChanged -= InvokeSuitCustomColorChanged;
            _closeButton.onClick.RemoveListener(InvokeCloseClicked);
            _previewDragArea.OnDragged -= OnPreviewDragged;
            DespawnPreview();
            base.OnDisable();
        }

        public override void SetSkinPalette(IReadOnlyList<Color> palette) =>
            _skinSection.SetPalette(palette);

        public override void SetSuitPalette(IReadOnlyList<Color> palette) =>
            _suitSection.SetPalette(palette);

        public override void ShowSkinChoice(Color color, int swatchIndex) {
            _skinSection.ShowChoice(color, swatchIndex);
            _skinColor = color;
            PaintPreview();
        }

        public override void ShowSuitChoice(Color color, int swatchIndex) {
            _suitSection.ShowChoice(color, swatchIndex);
            _suitColor = color;
            PaintPreview();
        }

        public override void ShowPortrait(Texture2D portrait) {
            _portrait = portrait;
            if (_preview != null)
                _preview.ShowPortrait(portrait);
        }

        private void SpawnPreview() {
            if (_preview != null)
                return;

            _preview = Instantiate(_previewPrefab, _previewPosition, Quaternion.identity);
            _previewImage.texture = _preview.Texture;
            PaintPreview();
            if (_portrait != null)
                _preview.ShowPortrait(_portrait);
        }

        private void DespawnPreview() {
            if (_preview == null)
                return;

            _previewImage.texture = null;
            Destroy(_preview.gameObject);
            _preview = null;
        }

        private void PaintPreview() {
            if (_preview != null)
                _preview.Paint(_skinColor, _suitColor);
        }

        private void OnPreviewDragged(float dragPixels) =>
            _preview.Turn(dragPixels);
    }
}
