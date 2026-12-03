using Features.NetworkModelModule.Scripts;

namespace Features.PoiChallengeModule {
    // A challenge's state as data: waiting, running or completed, the steps done of all, and who completed it when one
    // player did. Completed is final: nothing changes it any more.
    public readonly struct PoiChallengeState {
        public PoiChallengePhase Phase { get; }
        public int Done { get; }
        public int Total { get; }
        public PlayerKey CompletedBy { get; }

        public bool IsCompleted =>
            Phase == PoiChallengePhase.Completed;

        public PoiChallengeState(PoiChallengePhase phase, int done, int total, PlayerKey completedBy) {
            Phase = phase;
            Done = done;
            Total = total;
            CompletedBy = completedBy;
        }

        public static PoiChallengeState CreateWaiting(int total) =>
            new(PoiChallengePhase.Waiting, 0, total, default);

        public PoiChallengeState WithRunning() =>
            IsCompleted ? this : new PoiChallengeState(PoiChallengePhase.Running, Done, Total, CompletedBy);

        public PoiChallengeState WithStopped() =>
            IsCompleted ? this : new PoiChallengeState(PoiChallengePhase.Waiting, Done, Total, CompletedBy);

        public PoiChallengeState WithDone(int done) =>
            IsCompleted ? this : new PoiChallengeState(Phase, Clamp(done), Total, CompletedBy);

        // The steps all count as done; the player who did it, if one did (empty for the whole crew).
        public PoiChallengeState WithCompleted(PlayerKey completedBy) =>
            IsCompleted ? this : new PoiChallengeState(PoiChallengePhase.Completed, Total, Total, completedBy);

        private int Clamp(int done) =>
            done < 0 ? 0 : done > Total ? Total : done;
    }
}
