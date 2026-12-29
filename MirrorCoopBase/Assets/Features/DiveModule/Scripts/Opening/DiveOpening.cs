using Features.DiveModule.Continuation;
using Features.DiveModule.Death;
using Features.DiveModule.Planet;
using Features.DiveModule.ShopArrival;
using Features.RunLogModule.Contracts;
using Game.Connection;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Opening {
    // The start of a run: once every player has loaded the scene, the server lines the crew up and syncs when the
    // opening began; every peer shows the shot and blows the planet up by that clock, so all see the same. A player who
    // comes later finds the planet already gone. DiveStartConfiguration can skip it all and start the crew at the shop;
    // a run that goes on from a saved one always does.
    public sealed class DiveOpening : NetworkBehaviour {
        [SerializeField] private DivePlanetBlastStage _stage;
        [SerializeField] private DiveOpeningPlaces _places;
        [Tooltip("In front of the trader's window, used when the run starts at the shop.")]
        [SerializeField] private DiveOpeningPlaces _shopPlaces;
        [Tooltip("In front of the television on the yellow plane's island, used when the run starts there.")]
        [SerializeField] private DiveOpeningPlaces _cartridgeIslandPlaces;
        [SerializeField] private DiveOpeningShot _shot;
        [SerializeField] private DiveCrystalReward _reward;
        [SerializeField] private DiveFirstFlight _firstFlight;
        [Tooltip("Skipped in a run that starts at the shop: the shop is there at once.")]
        [SerializeField] private DiveShopArrival _shopArrival;
        [Tooltip("The first blast on the planet this long after the opening began, seconds. The black screen still covers " +
            "the first 1.5 s and takes 1.5 s to fade.")]
        [SerializeField, Min(0f)] private float _blastSeconds = 4.5f;

        [SyncVar] private double _startTime;
        [SyncVar] private bool _isSkipped;

        // This peer's player has the controls: the shot is over, or there was none.
        public bool IsOver => _isBlown && _shot.IsOn == false;
        public bool IsShotOn => _shot.IsOn;
        // The run started at the shop, with the planet already gone.
        public bool IsSkipped => _isSkipped;

        private ConnectionNetworkEvents _networkEvents;
        private DiveStartConfiguration _startConfiguration;
        private DiveContinuationModel _continuation;
        private bool _isShown;
        private bool _isBlown;
        private IRunLog _runLog;
        private bool _isOverLogged;

        [Inject]
        private void InjectDependencies(ConnectionNetworkEvents networkEvents, DiveStartConfiguration startConfiguration,
            IRunLog runLog, DiveContinuationModel continuation) {
            _continuation = continuation;
            _runLog = runLog;
            _startConfiguration = startConfiguration;
            _networkEvents = networkEvents;
            _networkEvents.MapReady += OnMapReady;
        }

        private void OnDestroy() {
            if (_networkEvents != null)
                _networkEvents.MapReady -= OnMapReady;
        }

        private void Update() {
            if (isServer && IsOver && _isOverLogged == false) {
                _isOverLogged = true;
                _runLog.Write("opening_over", $"skipped={_isSkipped}");
            }

            if (isClient == false || _startTime <= 0d || _isBlown)
                return;

            float seconds = (float)(NetworkTime.time - _startTime);
            if (_isShown == false) {
                _isShown = true;
                if (_isSkipped || seconds > _blastSeconds) {
                    _isBlown = true;
                    _stage.ShowBlownUp();
                    return;
                }

                _shot.Begin(seconds);
            }

            if (seconds < _blastSeconds)
                return;

            _isBlown = true;
            _stage.BlowUp(_startTime.GetHashCode());
        }

        private void OnMapReady() {
            if (isServer == false || _startTime > 0d)
                return;

            bool isOnIsland = _startConfiguration.StartsAtCartridgeIsland && _continuation.IsContinued == false;
            _isSkipped = _startConfiguration.StartsAtShop || isOnIsland || _continuation.IsContinued;
            PlacesFor(isOnIsland).ServerLineUp();
            _reward.ServerEmptyPockets();
            if (_isSkipped)
                _shopArrival.ServerSkip();
            else
                _firstFlight.ServerBegin();
            _startTime = NetworkTime.time;
        }

        private DiveOpeningPlaces PlacesFor(bool isOnIsland) {
            if (isOnIsland)
                return _cartridgeIslandPlaces;

            return _isSkipped ? _shopPlaces : _places;
        }
    }
}
