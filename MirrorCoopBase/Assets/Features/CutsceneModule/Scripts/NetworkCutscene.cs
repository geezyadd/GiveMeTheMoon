using Features.LoadingScreenModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.CutsceneModule {
    // A cutscene the whole crew sees at once: the server starts it, every peer runs it from the same moment. The screen
    // goes dark over the player's own view and comes back on the cutscene; what must not be seen (putting the crew in its
    // places) happens in the dark. Who joins in the middle sees the rest; who joins after it, or when it was skipped,
    // finds it already over.
    public abstract class NetworkCutscene : NetworkBehaviour {
        [Header("The dark before the cutscene")]
        [SerializeField, Min(0f)] private float _coverSeconds = 0.5f;
        [Tooltip("The server moves the crew in this time, so it must outlast the way to the players and back.")]
        [SerializeField, Min(0f)] private float _darkSeconds = 0.5f;
        [SerializeField, Min(0f)] private float _uncoverSeconds = 1f;

        [SyncVar] private bool _hasBegun;
        [SyncVar] private bool _isSkipped;
        [SyncVar] private double _startTime;

        private CutsceneStage _stage;
        private ILoadingScreenService _loadingScreen;
        private bool _isOn;
        private bool _isDark;
        private bool _isOver;
        private float _seconds;

        // On this peer.
        public bool IsOver => _isOver;

        // Seconds from here on are counted from the moment the screen is dark.
        protected abstract float Duration { get; }

        [Inject]
        private void InjectStage(CutsceneStage stage, ILoadingScreenService loadingScreen) {
            _stage = stage;
            _loadingScreen = loadingScreen;
        }

        [Server]
        public void ServerPlay() {
            if (_hasBegun)
                return;

            _startTime = NetworkTime.time;
            _hasBegun = true;
        }

        // Straight to what the cutscene leaves behind.
        [Server]
        public void ServerSkip() {
            _isSkipped = true;
            _hasBegun = true;
        }

        protected abstract CutsceneFrame FrameAt(float seconds);

        // Server: the screens have just gone dark.
        protected virtual void OnServerDark() { }

        // Every frame while it is on.
        protected virtual void OnPlayed(float seconds) { }

        // Also on a peer that saw none of it.
        protected virtual void OnOver() { }

        private void OnDisable() =>
            _stage?.End(this);

        private void Update() {
            if (_hasBegun == false || _isOver)
                return;

            // The network time only says where to start: it is corrected all the time, and the picture would jerk with it.
            if (_isOn)
                _seconds += Time.deltaTime;
            else
                _seconds = Mathf.Max(0f, (float)(NetworkTime.time - _startTime)) - _coverSeconds;

            if (_isSkipped || _seconds >= Duration) {
                _isOver = true;
                _stage.End(this);
                OnOver();
                return;
            }

            if (_isOn == false) {
                _isOn = true;
                _stage.Begin(this);
                _loadingScreen.CoverBriefly(_coverSeconds, _darkSeconds, _uncoverSeconds, GoDark);
            }

            if (_isDark == false)
                return;

            float seconds = Mathf.Max(0f, _seconds);
            OnPlayed(seconds);
            _stage.Show(this, FrameAt(seconds));
        }

        private void GoDark() {
            // The scene may be gone by the time the screen is dark.
            if (this == null || _isOver)
                return;

            _isDark = true;
            if (isServer)
                OnServerDark();
        }
    }
}
