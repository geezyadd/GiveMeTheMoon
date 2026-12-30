using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Features.VoiceModule.Microphone {
    // On the threshold's row of the settings window: how loud the microphone is now, drawn along the slider, so the
    // handle can be put between the breath and the voice. Bright while the microphone is over the handle.
    public sealed class MicrophoneLevelBar : MonoBehaviour {
        [SerializeField] private Slider _threshold;
        [Tooltip("Stretched from the left of the slider's track to the level.")]
        [SerializeField] private RectTransform _bar;
        [SerializeField] private Graphic _barGraphic;
        [SerializeField] private Color _quietColor = Color.grey;
        [SerializeField] private Color _loudColor = Color.white;
        [Tooltip("How fast the bar falls after a loud sound, decibels per second. It rises at once.")]
        [SerializeField, Min(1f)] private float _fallPerSecond = 40f;

        private MicrophoneLevelModel _levelModel;
        private float _shownDecibels = MicrophoneLevel.SILENCE;

        [Inject]
        private void InjectDependencies(MicrophoneLevelModel levelModel) =>
            _levelModel = levelModel;

        private void OnEnable() =>
            _shownDecibels = MicrophoneLevel.SILENCE;

        private void Update() {
            _shownDecibels = Mathf.Max(_levelModel.Decibels, _shownDecibels - _fallPerSecond * Time.unscaledDeltaTime);

            float share = Mathf.InverseLerp(_threshold.minValue, _threshold.maxValue, _shownDecibels);
            _bar.anchorMax = new Vector2(share, _bar.anchorMax.y);
            _barGraphic.color = _shownDecibels >= _threshold.value ? _loudColor : _quietColor;
        }
    }
}
