using System.Collections.Generic;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using UnityEngine;
using Zenject;

namespace Features.ConstellationModule.Scripts.Views {
    // Shows this peer's sky as ConstellationRevealModel says (filled from the synced sky): the shown constellation (or
    // every catalog constellation, all at the same reveal time) at its reveal time, and the one switched away from
    // fading out as a whole on a figure of its own, so the two can cross-fade; in the game every catalog star also stays
    // lit behind them on a third figure, with no lines.
    public sealed class ConstellationHighlightView : MonoBehaviour {
        // Far past any reveal: every star of the always-lit background is fully lit.
        private const float ALWAYS_LIT_SECONDS = 100000f;

        [SerializeField] private ConstellationFigureView _shownFigure;
        [SerializeField] private ConstellationFigureView _fadingFigure;
        [Tooltip("Every catalog star always lit behind the shown figures (no lines): the game's sky. Off in the lobby.")]
        [SerializeField] private bool _showsAllStars;
        [SerializeField] private ConstellationFigureView _starsFigure;

        private readonly List<ConstellationRevealTimeline> _shownTimelines = new();
        private readonly List<ConstellationRevealTimeline> _fadingTimelines = new();
        private readonly List<ConstellationRevealTimeline> _starsTimelines = new();

        private ConstellationRevealModel _constellationRevealModel;
        private ConstellationCatalog _constellationCatalog;
        private IConstellationRevealTimelineFactory _constellationRevealTimelineFactory;
        private IConstellationFadeRule _constellationFadeRule;

        [Inject]
        private void InjectDependencies(ConstellationRevealModel constellationRevealModel, ConstellationCatalog constellationCatalog, IConstellationRevealTimelineFactory constellationRevealTimelineFactory, IConstellationFadeRule constellationFadeRule) {
            _constellationRevealModel = constellationRevealModel;
            _constellationCatalog = constellationCatalog;
            _constellationRevealTimelineFactory = constellationRevealTimelineFactory;
            _constellationFadeRule = constellationFadeRule;
        }

        private void OnEnable() {
            _constellationRevealModel.OnFiguresChanged += OnFiguresChanged;
            OnFiguresChanged();
            if (_showsAllStars && _starsFigure != null)
                ShowFigure(_starsFigure, ConstellationRevealModel.ALL_STARS, _starsTimelines);
        }

        private void OnDisable() =>
            _constellationRevealModel.OnFiguresChanged -= OnFiguresChanged;

        private void LateUpdate() {
            if (_showsAllStars && _starsFigure != null)
                _starsFigure.Draw(_starsTimelines, ALWAYS_LIT_SECONDS, 1f, false);
            if (_constellationRevealModel.HasShown)
                _shownFigure.Draw(_shownTimelines, _constellationRevealModel.ShownRevealSeconds, 1f,
                    ConstellationRevealModel.DrawsLines(_constellationRevealModel.ShownConstellation));
            if (_constellationRevealModel.HasFading)
                _fadingFigure.Draw(_fadingTimelines, _constellationRevealModel.FadingRevealSeconds, _constellationFadeRule.GetFadeOutAlpha(_constellationRevealModel.FadingSeconds),
                    ConstellationRevealModel.DrawsLines(_constellationRevealModel.FadingConstellation));
        }

        private void ShowFigure(ConstellationFigureView figure, int constellationIndex, List<ConstellationRevealTimeline> timelines) {
            timelines.Clear();
            if (constellationIndex == ConstellationRevealModel.NO_CONSTELLATION) {
                figure.Clear();
                return;
            }

            IReadOnlyList<ConstellationDefinition> constellations = GetConstellations(constellationIndex);
            figure.Show(constellations);
            foreach (ConstellationDefinition constellation in constellations)
                timelines.Add(_constellationRevealTimelineFactory.Create(constellation));
        }

        private IReadOnlyList<ConstellationDefinition> GetConstellations(int constellationIndex) =>
            ConstellationRevealModel.IsWholeCatalog(constellationIndex) ? _constellationCatalog.Constellations : new[] { _constellationCatalog.Constellations[constellationIndex] };

        private void OnFiguresChanged() {
            ShowFigure(_shownFigure, _constellationRevealModel.ShownConstellation, _shownTimelines);
            ShowFigure(_fadingFigure, _constellationRevealModel.FadingConstellation, _fadingTimelines);
        }
    }
}
