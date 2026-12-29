using Features.ConstellationModule.Scripts.Core;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationModule.Scripts.Views;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.StarTelevisionModule.Search {
    // One found constellation on everybody's sky: it lights up star by star, stays, and fades out once the search is over.
    public sealed class StarSkyFigure : MonoBehaviour {
        [SerializeField] private StarSearch _search;
        [Tooltip("Which of the search's constellations.")]
        [SerializeField, Min(0)] private int _place;
        [SerializeField] private ConstellationFigureView _figure;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 2f;

        private ConstellationCatalog _catalog;
        private IConstellationRevealTimelineFactory _timelineFactory;
        private StarRevealTiming _timing;
        private ConstellationRevealTimeline[] _timeline;
        private string _shownId;
        private double _revealsAt;
        private float _alpha;

        [Inject]
        private void InjectDependencies(ConstellationCatalog catalog, IConstellationRevealTimelineFactory timelineFactory, StarRevealTiming timing) {
            _catalog = catalog;
            _timelineFactory = timelineFactory;
            _timing = timing;
        }

        private void LateUpdate() {
            bool isFound = _place < _search.Entries.Count && _search.Entries[_place].IsFound;
            if (isFound && _search.Entries[_place].ConstellationId != _shownId)
                Show(_search.Entries[_place]);
            if (_shownId == null)
                return;

            _alpha = isFound ? 1f : _alpha - Time.deltaTime / _fadeSeconds;
            if (_alpha > 0f) {
                _figure.Draw(_timeline, Mathf.Max(0f, (float)(NetworkTime.time - _revealsAt)), _alpha);
                return;
            }

            _shownId = null;
            _figure.Clear();
        }

        private void Show(StarSearchEntry entry) {
            if (_catalog.TryFindIndex(entry.ConstellationId, out int index) == false)
                return;

            ConstellationDefinition constellation = _catalog.Constellations[index];
            _shownId = entry.ConstellationId;
            _revealsAt = _timing.RevealsAt(entry);
            _timeline = new[] { _timelineFactory.Create(constellation) };
            _figure.Show(new[] { constellation });
        }
    }
}
