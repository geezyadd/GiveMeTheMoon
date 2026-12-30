using System;
using Mirror;
using UnityEngine;
using UnityEngine.Serialization;

namespace Features.DioramaModule.Level {
    // The end of the level: whoever reaches it is cheered and leaves through the glass; what the watcher moves goes home
    // for the next run.
    public sealed class DioramaGoal : NetworkBehaviour {
        [SerializeField] private Transform _prize;
        [SerializeField, Min(0.1f)] private float _reachMeters = 1.8f;
        [SerializeField, Min(0f)] private float _cheerSeconds = 2f;
        [Tooltip("A winner whose own peer has not left by then is put out by the server.")]
        [SerializeField, Min(1f)] private float _leaveLimitSeconds = 5f;
        [SerializeField] private ParticleSystem _cheer;
        [SerializeField] private DioramaDoor _wayOut;
        [FormerlySerializedAs("_crate")]
        [SerializeField] private DioramaLevelPiece _piece;

        [SyncVar(hook = nameof(OnTakenSynced))] private bool _isTaken;

        // Server only: somebody has reached it.
        public event Action ServerReached;

        private float _leaveTime;
        private NetworkIdentity _winner;
        private bool _isSentOut;

        public override void OnStartClient() =>
            ShowPrize();

        private void Update() {
            if (isServer == false)
                return;

            if (_isTaken == false)
                ServerFindWinner();
            else if (_winner == null)
                ServerRestart();
            else if (_isSentOut == false && Time.time >= _leaveTime)
                ServerSendOut();
            else if (_isSentOut && Time.time >= _leaveTime + _leaveLimitSeconds)
                ServerPutOut();
        }

        private void ServerFindWinner() {
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                NetworkIdentity player = connection.identity;
                if (player == null || Vector3.Distance(player.transform.position, _prize.position) > _reachMeters)
                    continue;

                _isTaken = true;
                _winner = player;
                _leaveTime = Time.time + _cheerSeconds;
                RpcCheer();
                ServerReached?.Invoke();
                return;
            }
        }

        private void ServerSendOut() {
            _isSentOut = true;
            TargetLeave(_winner.connectionToClient);
        }

        private void ServerPutOut() {
            DioramaPlacement.ServerPlace(_winner, _wayOut.Destination);
            _winner = null;
        }

        private void ServerRestart() {
            _isTaken = false;
            _isSentOut = false;
            _piece.ServerReturnHome();
        }

        [ClientRpc]
        private void RpcCheer() =>
            _cheer.Play(true);

        [TargetRpc]
        private void TargetLeave(NetworkConnectionToClient target) =>
            _wayOut.Travel(() => CmdLeave());

        [Command(requiresAuthority = false)]
        private void CmdLeave(NetworkConnectionToClient sender = null) {
            if (_isSentOut && _winner != null && sender.identity == _winner)
                ServerPutOut();
        }

        private void OnTakenSynced(bool previous, bool current) =>
            ShowPrize();

        private void ShowPrize() =>
            _prize.gameObject.SetActive(_isTaken == false);
    }
}
