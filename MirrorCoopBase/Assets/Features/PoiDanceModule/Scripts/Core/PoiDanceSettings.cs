using System.Collections.Generic;

namespace Features.PoiDanceModule.Core {
    // The dance's timing: each round's length (their count is the number of rounds), the pauses after a pass and after
    // a failure, the chorus, the grace for the clients' late emote signal and how far ahead the server starts a round.
    public readonly struct PoiDanceSettings {
        public IReadOnlyList<float> RoundSeconds { get; }
        public float PassPauseSeconds { get; }
        public float FailPauseSeconds { get; }
        public float ChorusSeconds { get; }
        public float JudgeGraceSeconds { get; }
        public float StartLeadSeconds { get; }

        public PoiDanceSettings(IReadOnlyList<float> roundSeconds, float passPauseSeconds, float failPauseSeconds, float chorusSeconds,
                                float judgeGraceSeconds, float startLeadSeconds) {
            RoundSeconds = roundSeconds;
            PassPauseSeconds = passPauseSeconds;
            FailPauseSeconds = failPauseSeconds;
            ChorusSeconds = chorusSeconds;
            JudgeGraceSeconds = judgeGraceSeconds;
            StartLeadSeconds = startLeadSeconds;
        }
    }
}
