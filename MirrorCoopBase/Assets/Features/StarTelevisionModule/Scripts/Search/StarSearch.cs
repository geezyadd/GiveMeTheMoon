using System;
using System.Collections.Generic;
using System.Linq;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Data;
using Features.DioramaModule.Cartridge;
using Features.DiveTutorialModule.Gathering;
using Features.DiveTutorialModule.Gathering.Generated;
using Features.TelescopeModule.Network;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.StarTelevisionModule.Search {
    // The search on the cartridge's island: while a cartridge is locked there, the crew has as many constellations to find as
    // it has players, everybody at a telescope their own one, one player alone all of them. The server deals them out;
    // what is found stays found, whoever dies, leaves the island or the session. Until the whole crew has gathered there
    // (StarIslandGathering) there is nothing to find and the telescopes are closed.
    public sealed class StarSearch : NetworkBehaviour {
        [Tooltip("In the scene: the telescopes of the island; there are never more constellations than telescopes.")]
        [SerializeField] private Telescope[] _telescopes = Array.Empty<Telescope>();
        [Tooltip("In the scene: the cartridges that are locked on the island.")]
        [SerializeField] private DioramaCartridge[] _cartridges = Array.Empty<DioramaCartridge>();

        private readonly SyncList<StarSearchEntry> _entries = new();
        // The constellation of each telescope's observer, empty: nobody looks through it.
        private readonly SyncList<string> _dealt = new();
        private readonly HashSet<string> _usedIds = new();

        private ConstellationCatalog _catalog;
        private ConstellationSearchRequests _requests;
        private StarRevealTiming _timing;
        private IReadOnlyIslandGatheringModel _gathering;
        private bool _isBegun;

        public IReadOnlyList<StarSearchEntry> Entries => _entries;
        public bool IsOn => _entries.Count > 0;
        public bool IsCartridgeLocked => _cartridges.Any(cartridge => cartridge.IsLocked);
        // All are found and the last one has been looked at.
        public bool IsDone => IsOn && _entries.All(IsLookedAt);
        // Who found the last one; 0: nobody yet.
        public uint LastFinder => IsOn ? _entries.OrderByDescending(entry => entry.FoundAt).First().FoundBy : 0;

        [Inject]
        private void InjectDependencies(ConstellationCatalog catalog, ConstellationSearchRequests requests, StarRevealTiming timing,
                                        IReadOnlyIslandGatheringModel gathering) {
            _catalog = catalog;
            _requests = requests;
            _timing = timing;
            _gathering = gathering;
        }

        public override void OnStartServer() {
            foreach (Telescope _ in _telescopes)
                _dealt.Add(string.Empty);
        }

        public override void OnStartClient() =>
            _requests.OnFound += ReportFound;

        public override void OnStopClient() =>
            _requests.OnFound -= ReportFound;

        public bool IsLookedAt(StarSearchEntry entry) =>
            _timing.IsLookedAt(entry, NetworkTime.time);

        public bool IsOwnTelescope(Telescope telescope) =>
            Array.IndexOf(_telescopes, telescope) >= 0;

        public bool IsAtTelescope(uint player) =>
            _telescopes.Any(telescope => telescope.Observer != null && telescope.Observer.netId == player);

        // What the player at this telescope looks for; false: it is not one of the island's, or there is nothing to find.
        public bool TryGetDealt(Telescope telescope, out StarSearchEntry entry) {
            entry = default;
            int index = Array.IndexOf(_telescopes, telescope);
            if (index < 0 || index >= _dealt.Count || string.IsNullOrEmpty(_dealt[index]))
                return false;

            int found = _entries.FindIndex(one => one.ConstellationId == _dealt[index]);
            if (found < 0)
                return false;

            entry = _entries[found];
            return true;
        }

        // The cartridge is out: the island has nothing to look for until the next one.
        [Server]
        public void ServerUnlockCartridge() {
            foreach (DioramaCartridge cartridge in _cartridges)
                if (cartridge.IsLocked)
                    cartridge.ServerUnlock();

            ServerEnd();
        }

        private void Update() {
            if (isServer == false)
                return;

            bool isLocked = IsCartridgeLocked;
            bool isGathered = _gathering.Phase == DiveGatheringPhase.Gathered;
            foreach (Telescope telescope in _telescopes)
                telescope.ServerSetClosed(isLocked && isGathered == false);

            if (isLocked == false || isGathered == false) {
                ServerEnd();
                return;
            }

            _isBegun |= _telescopes.Any(telescope => telescope.Observer != null);
            ServerFitCount();
            ServerDeal();
        }

        private void ServerEnd() {
            if (IsOn == false)
                return;

            _isBegun = false;
            _entries.Clear();
            for (int i = 0; i < _dealt.Count; i++)
                _dealt[i] = string.Empty;
        }

        private void ServerFitCount() {
            int players = NetworkServer.connections.Values.Count(connection => connection.identity != null);
            int wanted = StarSearchRule.WantedCount(_entries.Count, _entries.Count(entry => entry.IsFound), players, _telescopes.Length, _isBegun && IsOn);
            while (_entries.Count < wanted)
                _entries.Add(new StarSearchEntry(PickNewId()));
            while (_entries.Count > wanted)
                _entries.RemoveAt(FindLeastNeeded());
        }

        // Not one of the run's before, while there are any.
        private string PickNewId() {
            string[] free = _catalog.Constellations.Select(one => one.Id).Where(id => _usedIds.Contains(id) == false).ToArray();
            if (free.Length == 0) {
                _usedIds.Clear();
                free = _catalog.Constellations.Select(one => one.Id).Where(id => _entries.All(entry => entry.ConstellationId != id)).ToArray();
            }

            string picked = free[UnityEngine.Random.Range(0, free.Length)];
            _usedIds.Add(picked);
            return picked;
        }

        private int FindLeastNeeded() {
            int nobodys = _entries.FindIndex(entry => entry.IsFound == false && _dealt.Contains(entry.ConstellationId) == false);
            return nobodys >= 0 ? nobodys : _entries.FindIndex(entry => entry.IsFound == false);
        }

        private void ServerDeal() {
            for (int i = 0; i < _telescopes.Length; i++) {
                string dealt = _telescopes[i].Observer == null ? string.Empty : NextFor(i);
                if (_dealt[i] != dealt)
                    _dealt[i] = dealt;
            }
        }

        // The found one stays until it has been looked at, the last one for good.
        private string NextFor(int telescope) {
            string current = _dealt[telescope];
            int index = _entries.FindIndex(entry => entry.ConstellationId == current);
            if (index >= 0 && (_entries[index].IsFound == false || IsLookedAt(_entries[index]) == false))
                return current;

            string next = StarSearchRule.PickFor(_entries, _dealt.Where((_, other) => other != telescope).ToArray());
            return next ?? (index >= 0 ? current : string.Empty);
        }

        private void ReportFound(string constellationId) =>
            CmdReportFound(constellationId);

        [Command(requiresAuthority = false)]
        private void CmdReportFound(string constellationId, NetworkConnectionToClient sender = null) {
            if (sender == null || sender.identity == null)
                return;

            int telescope = Array.FindIndex(_telescopes, one => one.Observer == sender.identity);
            int index = _entries.FindIndex(entry => entry.ConstellationId == constellationId);
            if (telescope < 0 || index < 0 || _dealt[telescope] != constellationId || _entries[index].IsFound)
                return;

            _entries[index] = new StarSearchEntry(constellationId) {
                FoundAt = NetworkTime.time,
                FoundBy = sender.identity.netId
            };
        }
    }
}
