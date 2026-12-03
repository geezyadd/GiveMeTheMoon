using System;
using System.Collections.Generic;
using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Scripts.Core;
using Features.NetworkModelModule.Scripts;
using Features.PlayerProfileModule.Data;
using Features.PoiChallengeModule;
using Features.PoiFakeCardsModule.Core;
using Features.TelescopeModule;
using Features.TelescopeModule.Core;
using Features.TelescopeModule.Network;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // The fake cards point (spec 07) on the server: runs the riddle (PoiFakeCardsRiddle), points the fixed telescope at
    // each set's answer on the real sky and syncs the set every peer shows (the plates' constellations and turns, when it
    // shows; never which one is right). The first accepted press decides a set: the right card completes the point's
    // challenge and opens the reward (a gate: the reward names the guessed constellation and goes into the guesser's
    // hands); a wrong one gives the presser a fake card that explodes, and the next set is made at once and shown later.
    public sealed class PoiFakeCards : NetworkBehaviour, IPoiGuessRewardGate {
        private const string NO_ANSWER_MESSAGE = "Fake cards: no constellation is left to be the answer, the riddle does not run.";

        [SerializeField] private PoiChallenge _challenge;
        [SerializeField] private Telescope _telescope;
        [Tooltip("The card stands, one per plate, in the plates' order.")]
        [SerializeField] private PoiFakeCardsStand[] _stands;

        [SyncVar] private int _setNumber;
        [SyncVar] private double _shownAt = double.PositiveInfinity;
        [SyncVar] private string _finderName = string.Empty;

        private readonly SyncList<PoiFakeCardsPlate> _plates = new();
        private readonly List<string> _catalogIds = new();
        private readonly List<string> _takenConstellations = new();

        private PoiFakeCardsConfiguration _poiFakeCardsConfiguration;
        private ConstellationCatalog _constellationCatalog;
        private IConstellationAimService _constellationAimService;
        private IPoiFakeCardsTakenConstellations _poiFakeCardsTakenConstellations;
        private IPlayerIdentityService _playerIdentityService;
        private TelescopeConfiguration _telescopeConfiguration;
        private IPoiFakeCardFactory _poiFakeCardFactory;
        private PoiFakeCardsRiddle _riddle;
        private NetworkIdentity _guesser;
        private int _guessedStand;
        private double _turnEndsAt;

        public int SetNumber =>
            _setNumber;

        public IReadOnlyList<PoiFakeCardsPlate> Plates =>
            _plates;

        public bool IsSolved =>
            _challenge.State.IsCompleted;

        // Who took the real card (empty until then).
        public string FinderName =>
            _finderName;

        public Telescope Telescope =>
            _telescope;

        public bool IsServerOpen =>
            _riddle != null && _riddle.IsSolved;

        public Pose RewardPose =>
            _stands[_guessedStand].CardPose;

        public string GuessedConstellationId =>
            IsServerOpen ? _riddle.AnswerId : null;

        // The server only: the set the riddle runs now (0: none, it is solved or did not start) and its answer.
        public int ServerRunningSet =>
            _riddle != null && _riddle.IsSolved == false ? _riddle.SetNumber : 0;

        public string ServerAnswerId =>
            _riddle?.AnswerId;

        public event Action OnServerOpened;

        [Inject]
        private void InjectDependencies(PoiFakeCardsConfiguration poiFakeCardsConfiguration, ConstellationCatalog constellationCatalog,
                                        IConstellationAimService constellationAimService, IPoiFakeCardsTakenConstellations poiFakeCardsTakenConstellations,
                                        IPlayerIdentityService playerIdentityService, TelescopeConfiguration telescopeConfiguration,
                                        IPoiFakeCardFactory poiFakeCardFactory) {
            _poiFakeCardsConfiguration = poiFakeCardsConfiguration;
            _constellationCatalog = constellationCatalog;
            _constellationAimService = constellationAimService;
            _poiFakeCardsTakenConstellations = poiFakeCardsTakenConstellations;
            _playerIdentityService = playerIdentityService;
            _telescopeConfiguration = telescopeConfiguration;
            _poiFakeCardFactory = poiFakeCardFactory;
        }

        public override void OnStartServer() {
            _riddle = new PoiFakeCardsRiddle(_poiFakeCardsConfiguration.Times, _stands.Length, new System.Random(Environment.TickCount));
            _catalogIds.Clear();
            foreach (ConstellationDefinition constellation in _constellationCatalog.Constellations)
                _catalogIds.Add(constellation.Id);

            if (_challenge.State.IsCompleted == false)
                MakeSet();
        }

        public override void OnStopServer() =>
            _riddle = null;

        // Every peer: whether the set is up on the plates and its cards can be taken now.
        public bool IsSetShown(double now) =>
            IsSolved == false && _setNumber > 0 && now >= _shownAt;

        // The server only: when the answer may light up for a player who sits down now (after the telescope's turn and
        // the dark of sitting down).
        public double ServerRevealStart(double now) =>
            Math.Max(_turnEndsAt, now + _poiFakeCardsConfiguration.SeatRevealDelaySeconds);

        [Server]
        public void ServerPress(int stand, int setNumber, NetworkIdentity presser) {
            if (_riddle == null)
                return;

            PoiFakeCardsPress press = _riddle.Press(stand, setNumber, NetworkTime.time);
            if (press == PoiFakeCardsPress.Right)
                Solve(stand, presser);
            else if (press == PoiFakeCardsPress.Wrong)
                Fail(stand, presser);
        }

        // The telescope player gave up: the set goes and a new one comes, as after a wrong press but with no fake.
        [Server]
        public void ServerGiveUp() {
            if (_riddle != null && _riddle.TryGiveUp(NetworkTime.time))
                MakeSet();
        }

        [Server]
        public void ServerHandOver(GameObject reward) {
            if (_guesser != null && _guesser.TryGetComponent(out GrabController grab) && reward.TryGetComponent(out Grabbable grabbable))
                grab.ServerGive(grabbable);
        }

        private void Solve(int stand, NetworkIdentity presser) {
            _guesser = presser;
            _guessedStand = stand;
            _finderName = NameOf(presser);
            _challenge.ServerComplete(_playerIdentityService.GetKey(presser.connectionToClient));
            OnServerOpened?.Invoke();
        }

        private void Fail(int stand, NetworkIdentity presser) {
            _poiFakeCardFactory.ServerCreate(_stands[stand].CardPose, presser);
            MakeSet();
        }

        private void MakeSet() {
            _poiFakeCardsTakenConstellations.Collect(_takenConstellations);
            if (_riddle.TryMakeSet(_catalogIds, _takenConstellations) == false) {
                Debug.LogError(NO_ANSWER_MESSAGE, this);
                return;
            }

            _plates.Clear();
            foreach (PoiFakeCardsPlate plate in _riddle.Plates)
                _plates.Add(plate);

            _setNumber = _riddle.SetNumber;
            _shownAt = _riddle.ShownAt;
            PointTelescope(_riddle.AnswerId);
        }

        private void PointTelescope(string constellationId) {
            if (_constellationAimService.TryGetDirection(constellationId, out Vector3 direction) == false)
                return;

            _telescope.ServerPointAt(TelescopeAim.FromDirection(_telescope.Mount.ToMount(direction)));
            _turnEndsAt = NetworkTime.time + _telescopeConfiguration.FoundTurnSeconds;
        }

        private static string NameOf(NetworkIdentity player) =>
            player.TryGetComponent(out IPlayerProfileSource profile) && profile.Model != null ? profile.Model.DisplayName : string.Empty;
    }
}
