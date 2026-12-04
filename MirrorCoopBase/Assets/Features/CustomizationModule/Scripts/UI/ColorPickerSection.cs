using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Features.CustomizationModule.Scripts.UI {
    // A colour section of the customization window: the palette's swatches and a custom colour from hue, saturation
    // and value sliders, with a preview of the current choice.
    public sealed class ColorPickerSection : MonoBehaviour {
        private const float SAME_COLOR_TOLERANCE = 0.002f;

        [SerializeField] private ColorSwatchButton _swatchPrefab;
        [SerializeField] private Transform _swatchContainer;
        [SerializeField] private Slider _hueSlider;
        [SerializeField] private Slider _saturationSlider;
        [SerializeField] private Slider _valueSlider;
        [SerializeField] private Image _preview;

        private readonly List<ColorSwatchButton> _swatches = new();

        public event Action<int> OnSwatchClicked;
        public event Action<Color> OnCustomColorChanged;

        private void OnEnable() {
            _hueSlider.onValueChanged.AddListener(OnSliderChanged);
            _saturationSlider.onValueChanged.AddListener(OnSliderChanged);
            _valueSlider.onValueChanged.AddListener(OnSliderChanged);
        }

        private void OnDisable() {
            _hueSlider.onValueChanged.RemoveListener(OnSliderChanged);
            _saturationSlider.onValueChanged.RemoveListener(OnSliderChanged);
            _valueSlider.onValueChanged.RemoveListener(OnSliderChanged);
        }

        private void OnDestroy() {
            foreach (ColorSwatchButton swatch in _swatches)
                swatch.OnClicked -= InvokeSwatchClicked;
        }

        public void SetPalette(IReadOnlyList<Color> palette) {
            for (int i = _swatches.Count; i < palette.Count; i++)
                AddSwatch(i);

            for (int i = 0; i < _swatches.Count; i++) {
                bool isUsed = i < palette.Count;
                _swatches[i].gameObject.SetActive(isUsed);
                if (isUsed)
                    _swatches[i].Show(palette[i]);
            }
        }

        public void ShowChoice(Color color, int swatchIndex) {
            for (int i = 0; i < _swatches.Count; i++)
                _swatches[i].SetSelected(i == swatchIndex);

            _preview.color = color;
            // The sliders keep their hue while they already make this colour: a grey has no hue of its own.
            if (IsSame(ReadSliders(), color))
                return;

            Color.RGBToHSV(color, out float hue, out float saturation, out float value);
            _hueSlider.SetValueWithoutNotify(hue);
            _saturationSlider.SetValueWithoutNotify(saturation);
            _valueSlider.SetValueWithoutNotify(value);
        }

        private void AddSwatch(int index) {
            ColorSwatchButton swatch = Instantiate(_swatchPrefab, _swatchContainer);
            swatch.SetIndex(index);
            swatch.OnClicked += InvokeSwatchClicked;
            _swatches.Add(swatch);
        }

        private Color ReadSliders() =>
            Color.HSVToRGB(_hueSlider.value, _saturationSlider.value, _valueSlider.value);

        private static bool IsSame(Color first, Color second) =>
            Mathf.Abs(first.r - second.r) <= SAME_COLOR_TOLERANCE
            && Mathf.Abs(first.g - second.g) <= SAME_COLOR_TOLERANCE
            && Mathf.Abs(first.b - second.b) <= SAME_COLOR_TOLERANCE;

        private void InvokeSwatchClicked(int index) =>
            OnSwatchClicked?.Invoke(index);

        private void OnSliderChanged(float _) =>
            OnCustomColorChanged?.Invoke(ReadSliders());
    }
}
