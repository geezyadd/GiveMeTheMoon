using System;
using Features.NetworkModelModule.Scripts;
using Mirror;
using UnityEngine;

namespace Features.PoiChallengeModule {
    // The shared part of every point's challenge, synced to every peer (a late joiner gets it with the spawn): waiting,
    // running or completed, the steps done of all, and who completed it. The point's own mini-game writes it on the
    // server; a completed challenge never starts again, and the server hears once that it is completed. It knows
    // nothing about contracts, so the same challenge works in the lobby.
    public sealed class PoiChallenge : NetworkBehaviour {
        [Tooltip("How many steps the challenge has (the dome lights one bulb per step).")]
        [SerializeField, Min(1)] private int _steps = 1;

        [SyncVar(hook = nameof(OnPhaseSynced))] private PoiChallengePhase _phase = PoiChallengePhase.Waiting;
        [SyncVar(hook = nameof(OnDoneSynced))] private int _done;
        [SyncVar(hook = nameof(OnCompletedBySynced))] private string _completedBy;

        public PoiChallengeState State =>
            new(_phase, _done, _steps, new PlayerKey(_completedBy));

        // Every peer, whenever a synced part of the state arrives.
        public event Action OnStateChanged;

        // The server only, once.
        public event Action<PlayerKey> OnServerCompleted;

        [Server]
        public void ServerSetRunning(bool isRunning) =>
            Apply(isRunning ? State.WithRunning() : State.WithStopped());

        [Server]
        public void ServerSetDone(int done) =>
            Apply(State.WithDone(done));

        [Server]
        public void ServerComplete(PlayerKey completedBy) {
            if (State.IsCompleted)
                return;

            Apply(State.WithCompleted(completedBy));
            OnServerCompleted?.Invoke(completedBy);
        }

        private void Apply(PoiChallengeState state) {
            _phase = state.Phase;
            _done = state.Done;
            _completedBy = state.CompletedBy.Id;
        }

        private void OnPhaseSynced(PoiChallengePhase previous, PoiChallengePhase next) =>
            OnStateChanged?.Invoke();

        private void OnDoneSynced(int previous, int next) =>
            OnStateChanged?.Invoke();

        private void OnCompletedBySynced(string previous, string next) =>
            OnStateChanged?.Invoke();
    }
}
