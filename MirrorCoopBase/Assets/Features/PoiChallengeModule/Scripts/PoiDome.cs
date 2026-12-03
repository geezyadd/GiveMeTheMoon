using System;
using Features.NetworkModelModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PoiChallengeModule {
    // A clear dome over a point's reward: the reward under it is only a dummy that cannot be taken. Around it one bulb
    // per step of the point's challenge, the done steps lit. The completed challenge opens it (the shell shrinks away
    // over the opening time, from the same server time on every peer, so a late joiner sees it open); once it is fully
    // open the dummy is gone and the server tells, once, that the real reward may be laid out in its place.
    public sealed class PoiDome : NetworkBehaviour, IPoiRewardGate {
        [SerializeField] private PoiChallenge _challenge;
        [Tooltip("The clear shell; it shrinks away while the dome opens. Its colliders keep hands off the dummy until then.")]
        [SerializeField] private Transform _shell;
        [SerializeField] private Collider[] _shellColliders;
        [Tooltip("The reward's look-alike under the dome: no Grabbable, no collider.")]
        [SerializeField] private GameObject _dummy;
        [SerializeField] private Transform _rewardPoint;
        [Tooltip("One bulb per challenge step, in order; bulbs past the step count are hidden.")]
        [SerializeField] private Renderer[] _bulbs;
        [SerializeField] private Material _litBulbMaterial;
        [SerializeField] private Material _unlitBulbMaterial;
        [Tooltip("How long the dome takes to open, seconds.")]
        [SerializeField, Min(0f)] private float _openSeconds = 1f;

        [SyncVar] private double _openedAt = PoiDomeOpening.ClosedTime;

        private Vector3 _shellScale;
        private bool _isServerOpen;

        public bool IsServerOpen =>
            _isServerOpen;

        public Pose RewardPose =>
            new(_rewardPoint.position, _rewardPoint.rotation);

        public event Action OnServerOpened;

        private PoiDomeOpening Opening =>
            new(_openedAt, _openSeconds);

        private void Awake() =>
            _shellScale = _shell.localScale;

        public override void OnStartServer() =>
            _challenge.OnServerCompleted += OnChallengeCompleted;

        public override void OnStopServer() =>
            _challenge.OnServerCompleted -= OnChallengeCompleted;

        public override void OnStartClient() {
            _challenge.OnStateChanged += OnChallengeStateChanged;
            ShowBulbs();
        }

        public override void OnStopClient() =>
            _challenge.OnStateChanged -= OnChallengeStateChanged;

        private void Update() {
            if (NetworkClient.active == false && NetworkServer.active == false)
                return;

            double now = NetworkTime.time;
            ShowOpening(now);
            if (isServer && _isServerOpen == false && Opening.IsFullyOpen(now))
                OpenOnServer();
        }

        private void OpenOnServer() {
            _isServerOpen = true;
            OnServerOpened?.Invoke();
        }

        private void ShowOpening(double now) {
            float fraction = Opening.Fraction(now);
            _shell.localScale = _shellScale * (1f - fraction);
            _shell.gameObject.SetActive(fraction < 1f);
            _dummy.SetActive(Opening.IsFullyOpen(now) == false);
            for (int i = 0; i < _shellColliders.Length; i++)
                _shellColliders[i].enabled = Opening.HasBegun == false;
        }

        private void ShowBulbs() {
            PoiChallengeState state = _challenge.State;
            for (int i = 0; i < _bulbs.Length; i++) {
                _bulbs[i].gameObject.SetActive(i < state.Total);
                _bulbs[i].sharedMaterial = i < state.Done ? _litBulbMaterial : _unlitBulbMaterial;
            }
        }

        private void OnChallengeCompleted(PlayerKey completedBy) =>
            _openedAt = NetworkTime.time;

        private void OnChallengeStateChanged() =>
            ShowBulbs();
    }
}
