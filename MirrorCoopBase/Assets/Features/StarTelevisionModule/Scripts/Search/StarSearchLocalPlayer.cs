using Features.ConstellationSearchModule.Data;
using Features.TelescopeModule.Models;
using UnityEngine;
using Zenject;

namespace Features.StarTelevisionModule.Search {
    // Every peer: while the local player looks through one of the island's telescopes, the search on their screen is their own one.
    // Once they have found it and looked at it the telescope lets them go, and everybody once all are found.
    public sealed class StarSearchLocalPlayer : MonoBehaviour {
        [SerializeField] private StarSearch _search;

        private LocalTelescopeModel _localTelescope;
        private ShownConstellationSearch _shownSearch;
        private StarSearchEntry? _ownFind;

        [Inject]
        private void InjectDependencies(LocalTelescopeModel localTelescope, ShownConstellationSearch shownSearch) {
            _localTelescope = localTelescope;
            _shownSearch = shownSearch;
        }

        private void OnDisable() =>
            _shownSearch?.ClearOwn();

        private void Update() {
            if (_localTelescope.Current == null || _search.IsOwnTelescope(_localTelescope.Current) == false) {
                _ownFind = null;
                _shownSearch.ClearOwn();
                return;
            }

            // The find is remembered: the server deals the next one to this telescope as soon as it has been looked at.
            if (_search.TryGetDealt(_localTelescope.Current, out StarSearchEntry entry) && entry.IsFound)
                _ownFind = entry;

            StarSearchEntry shown = _ownFind ?? entry;
            if (string.IsNullOrEmpty(shown.ConstellationId))
                _shownSearch.ClearOwn();
            else
                _shownSearch.SetOwn(shown.ConstellationId, shown.IsFound ? ConstellationSearchPhase.Found : ConstellationSearchPhase.Searching);

            if (_search.IsDone || (_ownFind.HasValue && _search.IsLookedAt(_ownFind.Value)))
                _localTelescope.RequestLeave();
        }
    }
}
