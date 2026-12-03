using System.Collections.Generic;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationModule.Scripts.Views;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // This peer only: the riddle's constellation lit on its own sky (figures on the Sky layer, so the telescope sees
    // them), revealed star by star and faded out like the shared sky's, from a reveal model of its own: the shared
    // sky (an observatory's search) never touches it and it never lights anything for the others.
    public sealed class PoiFakeCardsSkyView : MonoBehaviour {
        [SerializeField] private ConstellationFigureView _shownFigure;
        [SerializeField] private ConstellationFigureView _fadingFigure;

        private readonly ConstellationRevealModel _reveal = new();
        private readonly List<ConstellationRevealTimeline> _shownTimelines = new();
        private readonly List<ConstellationRevealTimeline> _fadingTimelines = new();

        private ConstellationCatalog _constellationCatalog;
        private IConstellationRevealTimelineFactory _constellationRevealTimelineFactory;
        private IConstellationFadeRule _constellationFadeRule;

        public bool IsLit =>
            _reveal.HasShown;

        [Inject]
        private void InjectDependencies(ConstellationCatalog constellationCatalog, IConstellationRevealTimelineFactory constellationRevealTimelineFactory,
                                        IConstellationFadeRule constellationFadeRule) {
            _constellationCatalog = constellationCatalog;
            _constellationRevealTimelineFactory = constellationRevealTimelineFactory;
            _constellationFadeRule = constellationFadeRule;
        }

        private void OnEnable() =>
            _reveal.OnFiguresChanged += OnFiguresChanged;

        private void OnDisable() {
            _reveal.OnFiguresChanged -= OnFiguresChanged;
            _reveal.Clear();
            _shownFigure.Clear();
            _fadingFigure.Clear();
        }

        // Lights the constellation from the server time on; the one lit before fades out.
        public void Show(string constellationId, double revealStartTime) {
            if (_constellationCatalog.TryFindIndex(constellationId, out int index))
                _reveal.Show(index, revealStartTime, NetworkTime.time);
        }

        public void Hide() =>
            _reveal.Hide(NetworkTime.time);

        private void LateUpdate() {
            _reveal.SetTime(NetworkTime.time);
            if (_reveal.HasFading && _constellationFadeRule.IsFadeOutOver(_reveal.FadingSeconds))
                _reveal.EndFading();
            if (_reveal.HasShown)
                _shownFigure.Draw(_shownTimelines, _reveal.ShownRevealSeconds, 1f);
            if (_reveal.HasFading)
                _fadingFigure.Draw(_fadingTimelines, _reveal.FadingRevealSeconds, _constellationFadeRule.GetFadeOutAlpha(_reveal.FadingSeconds));
        }

        private void ShowFigure(ConstellationFigureView figure, int constellationIndex, List<ConstellationRevealTimeline> timelines) {
            timelines.Clear();
            if (constellationIndex == ConstellationRevealModel.NO_CONSTELLATION) {
                figure.Clear();
                return;
            }

            ConstellationDefinition constellation = _constellationCatalog.Constellations[constellationIndex];
            figure.Show(new[] { constellation });
            timelines.Add(_constellationRevealTimelineFactory.Create(constellation));
        }

        private void OnFiguresChanged() {
            ShowFigure(_shownFigure, _reveal.ShownConstellation, _shownTimelines);
            ShowFigure(_fadingFigure, _reveal.FadingConstellation, _fadingTimelines);
        }
    }
}
