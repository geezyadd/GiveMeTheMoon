using System;
using Features.ConstellationModule.Scripts.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.ConstellationSearchModule.Scripts.UI {
    public sealed class ConstellationChartView : ConstellationChartViewBase {
        private const float MIN_VIEW_TANGENT = 0.01f;
        private const float FULL_TURN = Mathf.PI * 2f;

        [Tooltip("Full-screen holder of the chart; on while a chart is shown or fades. Its alpha is the fade.")]
        [SerializeField] private CanvasGroup _chartGroup;
        [Tooltip("The chart's lines, anchored at the screen's centre; their size follows the camera's view angle.")]
        [SerializeField] private RawImage _linesImage;
        [Tooltip("The chart's stars, over the lines with the same rect; their brightness pulses.")]
        [SerializeField] private RawImage _starsImage;
        [SerializeField] private TMP_Text _nameLabel;
        [Tooltip("The panel whose height is the screen's height in canvas units.")]
        [SerializeField] private RectTransform _screenRect;
        [Tooltip("Pulses of the chart's stars per second.")]
        [SerializeField, Min(0f)] private float _starPulsesPerSecond = 0.8f;
        [Tooltip("The stars' brightness at the bottom of a pulse (1 at the top).")]
        [SerializeField, Range(0f, 1f)] private float _starPulseLow = 0.35f;

        private float _halfSideTangent;
        private float _fadeSeconds;
        private float _targetAlpha;

        public override event Action OnFadedOut;

        private bool IsChartOn => _chartGroup.gameObject.activeSelf;

        public override void ShowChart(ConstellationChart chart, string constellationName, float fadeSeconds) {
            _linesImage.texture = chart.Lines;
            _starsImage.texture = chart.Stars;
            _nameLabel.text = constellationName;
            _halfSideTangent = chart.HalfSideTangent;
            if (IsChartOn == false)
                _chartGroup.alpha = 0f;

            _chartGroup.gameObject.SetActive(true);
            FadeTo(1f, fadeSeconds);
        }

        public override void FadeOutChart(float fadeSeconds) {
            if (IsChartOn)
                FadeTo(0f, fadeSeconds);
            else
                OnFadedOut?.Invoke();
        }

        // A pinhole camera puts a direction at (tangent / half view tangent) of the half screen height from the centre.
        public override void FitChart(float halfViewTangent) {
            float side = _screenRect.rect.height * _halfSideTangent / Mathf.Max(halfViewTangent, MIN_VIEW_TANGENT);
            _linesImage.rectTransform.sizeDelta = new Vector2(side, side);
        }

        private void Update() {
            if (IsChartOn == false)
                return;

            PulseStars();
            Fade(Time.unscaledDeltaTime);
        }

        private void PulseStars() {
            float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * _starPulsesPerSecond * FULL_TURN);
            Color color = _starsImage.color;
            color.a = Mathf.Lerp(_starPulseLow, 1f, wave);
            _starsImage.color = color;
        }

        private void FadeTo(float alpha, float fadeSeconds) {
            _targetAlpha = alpha;
            _fadeSeconds = fadeSeconds;
            Fade(0f);
        }

        private void Fade(float seconds) {
            _chartGroup.alpha = _fadeSeconds > 0f ? Mathf.MoveTowards(_chartGroup.alpha, _targetAlpha, seconds / _fadeSeconds) : _targetAlpha;
            if (_targetAlpha <= 0f && _chartGroup.alpha <= 0f)
                TurnChartOff();
        }

        private void TurnChartOff() {
            _chartGroup.gameObject.SetActive(false);
            _linesImage.texture = null;
            _starsImage.texture = null;
            OnFadedOut?.Invoke();
        }
    }
}
