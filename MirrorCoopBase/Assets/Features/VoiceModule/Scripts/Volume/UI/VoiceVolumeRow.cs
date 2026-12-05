using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.VoiceModule.Volume.UI {
    // One row of the pause menu's voice volumes: the player's name, a slider (0 to 1) and the value in percent.
    public sealed class VoiceVolumeRow : MonoBehaviour {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Slider _slider;
        [SerializeField] private TMP_Text _valueText;

        public event Action<float> OnValueChanged;

        private void OnEnable() =>
            _slider.onValueChanged.AddListener(OnSliderChanged);

        private void OnDisable() =>
            _slider.onValueChanged.RemoveListener(OnSliderChanged);

        public void SetLabel(string label) =>
            _label.text = label;

        public void SetValue(float value) {
            _slider.wholeNumbers = false;
            _slider.minValue = 0f;
            _slider.maxValue = 1f;
            _slider.SetValueWithoutNotify(value);
            ShowValue(value);
        }

        private void OnSliderChanged(float value) {
            ShowValue(value);
            OnValueChanged?.Invoke(value);
        }

        private void ShowValue(float value) =>
            _valueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}
