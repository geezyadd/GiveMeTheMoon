using System;
using System.Collections.Generic;

namespace Features.PoiDanceModule.Core {
    // The dance on the server, one tick at a time from the server time: the button starts a round when every live
    // player is on the floor; the dummy dances and at the round's end every dancer of the round (the live players at
    // its start, those who died or left are no longer waited for) must dance its dance; the clients' signal may come up
    // to the grace time late. A pass lights a step and the next round starts after a pause with another dance; a failure
    // throws the floor and starts the same round again with another dance once everyone is back up on the floor (else
    // the button). After the last round the chorus plays, then the challenge is completed.
    public sealed class PoiDanceGame {
        private const int NO_DANCE = -1;

        private readonly PoiDanceSettings _settings;
        private readonly IReadOnlyList<int> _dances;
        private readonly Random _random;
        private readonly PoiDanceChooser _chooser = new();
        private readonly PoiDanceCrewRule _crewRule = new();
        private readonly List<string> _dancers = new();
        private readonly List<int> _passedDances = new();

        public PoiDancePhase Phase { get; private set; } = PoiDancePhase.Waiting;
        public int RoundsPassed { get; private set; }
        public int DanceIndex { get; private set; } = NO_DANCE;
        public double RoundStartsAt { get; private set; }
        public double RoundEndsAt { get; private set; }
        public double PhaseEndsAt { get; private set; }

        public int RoundCount =>
            _settings.RoundSeconds.Count;

        public PoiDanceGame(PoiDanceSettings settings, IReadOnlyList<int> dances, Random random) {
            _settings = settings;
            _dances = dances;
            _random = random;
        }

        public bool CanStart(IReadOnlyList<PoiDancer> dancers) =>
            Phase == PoiDancePhase.Waiting && _crewRule.IsEveryoneOnFloor(dancers);

        public bool TryStart(double now, IReadOnlyList<PoiDancer> dancers) {
            if (CanStart(dancers) == false)
                return false;

            StartRound(now, dancers);
            return true;
        }

        public PoiDanceTickResult Tick(double now, IReadOnlyList<PoiDancer> dancers) {
            switch (Phase) {
                case PoiDancePhase.Round:
                    return TickRound(now, dancers);
                case PoiDancePhase.Passed:
                    return now >= PhaseEndsAt ? StartOrWait(now, dancers, _crewRule.IsEveryoneOnFloor(dancers)) : PoiDanceTickResult.None;
                case PoiDancePhase.Failed:
                    return now >= PhaseEndsAt ? StartOrWait(now, dancers, _crewRule.IsEveryoneUpOnFloor(dancers)) : PoiDanceTickResult.None;
                case PoiDancePhase.Chorus:
                    return now >= PhaseEndsAt ? Complete() : PoiDanceTickResult.None;
                default:
                    return PoiDanceTickResult.None;
            }
        }

        private PoiDanceTickResult TickRound(double now, IReadOnlyList<PoiDancer> dancers) {
            DropGoneDancers(dancers);
            if (_dancers.Count == 0) {
                Phase = PoiDancePhase.Waiting;
                return PoiDanceTickResult.Stopped;
            }

            if (now < RoundEndsAt)
                return PoiDanceTickResult.None;

            if (IsEveryDancerRight(dancers))
                return Pass(now);

            return now >= RoundEndsAt + _settings.JudgeGraceSeconds ? Fail(now) : PoiDanceTickResult.None;
        }

        private PoiDanceTickResult Pass(double now) {
            RoundsPassed++;
            _passedDances.Add(DanceIndex);
            bool isLast = RoundsPassed >= RoundCount;
            Phase = isLast ? PoiDancePhase.Chorus : PoiDancePhase.Passed;
            PhaseEndsAt = now + (isLast ? _settings.ChorusSeconds : _settings.PassPauseSeconds);
            return PoiDanceTickResult.RoundPassed;
        }

        private PoiDanceTickResult Fail(double now) {
            Phase = PoiDancePhase.Failed;
            PhaseEndsAt = now + _settings.FailPauseSeconds;
            return PoiDanceTickResult.RoundFailed;
        }

        private PoiDanceTickResult Complete() {
            Phase = PoiDancePhase.Completed;
            DanceIndex = NO_DANCE;
            return PoiDanceTickResult.Completed;
        }

        private PoiDanceTickResult StartOrWait(double now, IReadOnlyList<PoiDancer> dancers, bool isCrewReady) {
            if (isCrewReady == false) {
                Phase = PoiDancePhase.Waiting;
                return PoiDanceTickResult.Stopped;
            }

            StartRound(now, dancers);
            return PoiDanceTickResult.RoundStarted;
        }

        private void StartRound(double now, IReadOnlyList<PoiDancer> dancers) {
            _dancers.Clear();
            for (int i = 0; i < dancers.Count; i++) {
                if (dancers[i].IsAlive)
                    _dancers.Add(dancers[i].Key);
            }

            DanceIndex = _chooser.Choose(_dances, DanceIndex, _passedDances, _random);
            RoundStartsAt = now + _settings.StartLeadSeconds;
            RoundEndsAt = RoundStartsAt + _settings.RoundSeconds[RoundsPassed];
            Phase = PoiDancePhase.Round;
        }

        // Who died or left during the round is no longer waited for.
        private void DropGoneDancers(IReadOnlyList<PoiDancer> dancers) {
            for (int i = _dancers.Count - 1; i >= 0; i--) {
                if (TryFind(dancers, _dancers[i], out PoiDancer dancer) == false || dancer.IsAlive == false)
                    _dancers.RemoveAt(i);
            }
        }

        private bool IsEveryDancerRight(IReadOnlyList<PoiDancer> dancers) {
            foreach (string key in _dancers) {
                if (TryFind(dancers, key, out PoiDancer dancer) == false || _crewRule.IsDancing(dancer, DanceIndex) == false)
                    return false;
            }

            return true;
        }

        private static bool TryFind(IReadOnlyList<PoiDancer> dancers, string key, out PoiDancer dancer) {
            dancer = default;
            for (int i = 0; i < dancers.Count; i++) {
                if (dancers[i].Key != key)
                    continue;

                dancer = dancers[i];
                return true;
            }

            return false;
        }
    }
}
