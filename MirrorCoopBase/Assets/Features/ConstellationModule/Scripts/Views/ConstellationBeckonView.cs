using System.Collections.Generic;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using UnityEngine;
using Zenject;

namespace Features.ConstellationModule.Scripts.Views {
    // Draws the stars of the beckoned constellation (ConstellationBeckonModel) once more over the sky, pulsing with the
    // model's strength, so the eye finds it; no lines. Nothing while no constellation is beckoned.
    public sealed class ConstellationBeckonView : MonoBehaviour {
        private const float ALWAYS_LIT_SECONDS = 100000f;
        private const float FULL_TURN = Mathf.PI * 2f;

        [SerializeField] private ConstellationFigureView _figure;
        [Tooltip("Pulses per second.")]
        [SerializeField, Min(0.01f)] private float _pulsesPerSecond = 0.8f;
        [Tooltip("The faintest the pulse gets at full strength (0..1 of the brightest).")]
        [SerializeField, Range(0f, 1f)] private float _pulseLow = 0.15f;

        private readonly List<ConstellationRevealTimeline> _timelines = new();

        private ConstellationBeckonModel _constellationBeckonModel;
        private ConstellationCatalog _constellationCatalog;
        private IConstellationRevealTimelineFactory _constellationRevealTimelineFactory;
        private string _shownId;

        [Inject]
        private void InjectDependencies(ConstellationBeckonModel constellationBeckonModel, ConstellationCatalog constellationCatalog,
                                        IConstellationRevealTimelineFactory constellationRevealTimelineFactory) {
            _constellationBeckonModel = constellationBeckonModel;
            _constellationCatalog = constellationCatalog;
            _constellationRevealTimelineFactory = constellationRevealTimelineFactory;
        }

        private void LateUpdate() {
            if (_constellationBeckonModel == null || _figure == null)
                return;

            string id = _constellationBeckonModel.Strength > 0f ? _constellationBeckonModel.ConstellationId : null;
            if (id != _shownId)
                Show(id);

            if (_shownId == null)
                return;

            float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * _pulsesPerSecond * FULL_TURN);
            float alpha = _constellationBeckonModel.Strength * Mathf.Lerp(_pulseLow, 1f, wave);
            _figure.Draw(_timelines, ALWAYS_LIT_SECONDS, alpha, false);
        }

        private void Show(string id) {
            _shownId = null;
            _timelines.Clear();
            if (id == null || _constellationCatalog.TryFindIndex(id, out int index) == false) {
                _figure.Clear();
                return;
            }

            ConstellationDefinition constellation = _constellationCatalog.Constellations[index];
            _figure.Show(new[] { constellation });
            _timelines.Add(_constellationRevealTimelineFactory.Create(constellation));
            _shownId = id;
        }
    }
}
