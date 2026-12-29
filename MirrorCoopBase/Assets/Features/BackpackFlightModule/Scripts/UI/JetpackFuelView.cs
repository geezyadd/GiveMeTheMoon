using System.Collections.Generic;
using Features.HudStyleModule;
using TMPro;
using UnityEngine;

namespace Features.BackpackFlightModule.UI {
    // The jetpack's fuel under the air and drawn like it: a thin orange line with the bursts left under it, one section
    // for every burst, turning to the low colour and pulsing when little is left. What a burst takes runs out quickly
    // from right to left.
    public sealed class JetpackFuelView : JetpackFuelViewBase {
        private const string JUMPS_FORMAT = "{0} <alpha=#88>/ {1}";

        [SerializeField] private GameObject _content;
        [Tooltip("One section of the line, copied for every burst the jetpack holds; hidden itself.")]
        [SerializeField] private HudLine _sectionTemplate;
        [SerializeField] private TMP_Text _jumpsLeft;
        [SerializeField] private Color _normalColor = new Color(1f, 0.58f, 0.12f, 1f);
        [SerializeField] private Color _lowColor = new Color(1f, 0.3f, 0.3f, 1f);
        [Tooltip("How many times a second the line pulses while the fuel is low.")]
        [SerializeField, Min(0f)] private float _lowPulseRate = 2.5f;
        [Tooltip("The gap between two sections, canvas units.")]
        [SerializeField, Min(0f)] private float _gap = 6f;
        [Tooltip("How many sections the line drains a second at most.")]
        [SerializeField, Min(0.1f)] private float _sectionsPerSecond = 4f;

        private readonly List<HudLine> _sections = new();

        private float _fuel;
        private float _shownFuel;
        private int _jumps;
        private bool _isLow;

        public override void SetBarVisible(bool isVisible) =>
            _content.SetActive(isVisible);

        public override void SetFuel(float fuel, int jumps, bool isLow) {
            // A jetpack that was not there a moment ago shows its fuel as it is.
            if (_jumps == 0)
                _shownFuel = fuel;

            _fuel = fuel;
            if (_jumps != jumps) {
                _jumps = jumps;
                LayOutSections();
            }

            _isLow = isLow;
            if (isLow == false)
                SetColor(_normalColor);

            _jumpsLeft.SetText(JUMPS_FORMAT, JetpackFuel.JumpsLeft(fuel), jumps);
            ShowFuel();
        }

        private void Update() {
            if (_shownFuel != _fuel) {
                _shownFuel = Mathf.Max(_fuel, _shownFuel - _sectionsPerSecond * Time.deltaTime);
                ShowFuel();
            }

            if (_isLow == false)
                return;

            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * _lowPulseRate * Mathf.PI * 2f);
            SetColor(Color.Lerp(_lowColor, Color.white, pulse * 0.5f));
        }

        private void LayOutSections() {
            while (_sections.Count < _jumps)
                _sections.Add(Instantiate(_sectionTemplate, _sectionTemplate.transform.parent));

            for (int i = 0; i < _sections.Count; i++) {
                _sections[i].gameObject.SetActive(i < _jumps);
                if (i >= _jumps)
                    continue;

                var rect = (RectTransform)_sections[i].transform;
                rect.anchorMin = new Vector2((float)i / _jumps, 0f);
                rect.anchorMax = new Vector2((i + 1f) / _jumps, 1f);
                rect.offsetMin = new Vector2(i > 0 ? _gap * 0.5f : 0f, 0f);
                rect.offsetMax = new Vector2(i < _jumps - 1 ? -_gap * 0.5f : 0f, 0f);
            }
        }

        private void ShowFuel() {
            for (int i = 0; i < _jumps; i++)
                _sections[i].SetShare(_shownFuel - i);
        }

        private void SetColor(Color color) {
            for (int i = 0; i < _jumps; i++)
                _sections[i].SetColor(color);
        }
    }
}
