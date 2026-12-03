using Features.ConstellationModule.Scripts.Core;
using Features.PoiFakeCardsModule.Core;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // Every peer: the plates' charts of the set that is up now (built from the constellations' data when it shows, all
    // gone at once when a card is taken). A chart is built at the configured texture size whatever the
    // constellation's angular size, so its lines and stars read the same on every plate.
    public sealed class PoiFakeCardsChartsView : MonoBehaviour {
        private const int NO_SET = 0;
        private const float PROBE_PIXELS_PER_TANGENT = 1f;

        [SerializeField] private PoiFakeCards _riddle;
        [Tooltip("One chart per plate, in the riddle's plate order.")]
        [SerializeField] private PoiFakeCardsChart[] _charts;
        [Tooltip("The lines' look (transparent, unlit); each chart gets its own copy with its texture.")]
        [SerializeField] private Material _linesMaterial;
        [SerializeField] private Material _starsMaterial;

        private IConstellationChartBuilder _constellationChartBuilder;
        private PoiFakeCardsConfiguration _poiFakeCardsConfiguration;
        private int _shownSet = NO_SET;

        [Inject]
        private void InjectDependencies(IConstellationChartBuilder constellationChartBuilder, PoiFakeCardsConfiguration poiFakeCardsConfiguration) {
            _constellationChartBuilder = constellationChartBuilder;
            _poiFakeCardsConfiguration = poiFakeCardsConfiguration;
        }

        private void OnDisable() =>
            ClearAll();

        private void LateUpdate() {
            int set = _riddle.IsSetShown(NetworkTime.time) ? _riddle.SetNumber : NO_SET;
            if (set == _shownSet)
                return;

            ClearAll();
            _shownSet = set;
            if (set != NO_SET)
                ShowAll();
        }

        private void ShowAll() {
            for (int i = 0; i < _charts.Length && i < _riddle.Plates.Count; i++) {
                PoiFakeCardsPlate plate = _riddle.Plates[i];
                if (TryBuild(plate.ConstellationId, out ConstellationChart chart))
                    _charts[i].Show(chart, plate.TurnDegrees, _linesMaterial, _starsMaterial);
            }
        }

        // A first tiny build tells the chart's angular size; the real one is then sized to the configured pixels.
        private bool TryBuild(string constellationId, out ConstellationChart chart) {
            chart = default;
            if (_constellationChartBuilder.TryBuild(constellationId, PROBE_PIXELS_PER_TANGENT, out ConstellationChart probe) == false)
                return false;

            Destroy(probe.Lines);
            Destroy(probe.Stars);
            float pixelsPerTangent = _poiFakeCardsConfiguration.ChartPixels / (2f * probe.HalfSideTangent);
            return _constellationChartBuilder.TryBuild(constellationId, pixelsPerTangent, out chart);
        }

        private void ClearAll() {
            _shownSet = NO_SET;
            foreach (PoiFakeCardsChart chart in _charts)
                chart.Clear();
        }
    }
}
