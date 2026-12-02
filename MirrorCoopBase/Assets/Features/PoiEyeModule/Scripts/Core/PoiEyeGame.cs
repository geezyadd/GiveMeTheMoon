using System.Collections.Generic;
using UnityEngine;

namespace Features.PoiEyeModule.Core {
    // The eye's rules on the server, one physics step at a time (spec 05): the signals, red's circles, the aim at
    // players without the mark, and the shots. Leaving a circle is judged by the player's own peer and reported
    // (ReportMoved); the server only checks the report against the circles it gave. A caught player is shot even if they step back or the signal changes;
    // the blast goes off a little in front of them on the eye's side, and everyone it may reach is not checked again
    // in that red. Once the point is passed the eye is finished: no circles, no aim, no new shots.
    public sealed class PoiEyeGame {
        private readonly PoiEyeSettings _settings;
        private readonly PoiEyeSignalCycle _cycle;
        private readonly PoiEyeRedJudge _redJudge = new();
        private readonly PoiEyeIntruderWatch _intruderWatch = new();
        private readonly List<PoiEyeShot> _shots = new();
        private readonly List<PoiEyeShot> _newShots = new();
        private readonly List<PoiEyeHit> _hits = new();
        private readonly List<string> _reports = new();

        public PoiEyeSignal Signal =>
            _cycle.Signal;

        public double SignalEndsAt =>
            _cycle.EndsAt;

        public IReadOnlyList<PoiEyeCircle> Circles =>
            _redJudge.Circles;

        public string AimTargetId =>
            _intruderWatch.AimTargetId;

        public double AimStartedAt =>
            _intruderWatch.AimStartedAt;

        // Whom the eye looks at: the last player it chose to shoot; empty: down the bridge.
        public string LookTargetId { get; private set; } = string.Empty;

        public bool HasSignalChanged { get; private set; }

        public bool HaveCirclesChanged { get; private set; }

        // The shots chosen on the last step.
        public IReadOnlyList<PoiEyeShot> NewShots =>
            _newShots;

        // The shots that arrived on the last step.
        public IReadOnlyList<PoiEyeHit> Hits =>
            _hits;

        public PoiEyeGame(PoiEyeSettings settings, PoiEyeSignalTimes signalTimes, System.Random random) {
            _settings = settings;
            _cycle = new PoiEyeSignalCycle(signalTimes, random);
        }

        public void Tick(double now, float deltaSeconds, Vector3 eyeLocal, IReadOnlyList<PoiEyeWalker> walkers) {
            HasSignalChanged = false;
            HaveCirclesChanged = false;
            _newShots.Clear();
            _hits.Clear();
            if (_cycle.Signal != PoiEyeSignal.Finished) {
                TickSignal(now, walkers);
                TickRed(now, eyeLocal, walkers);
                TickIntruders(now, eyeLocal, walkers);
            }

            _reports.Clear();
            FlyShots(now, deltaSeconds, eyeLocal, walkers);
        }

        // The player's own peer saw them leave their circle; handled on the next step.
        public void ReportMoved(string playerId) {
            if (_reports.Contains(playerId) == false)
                _reports.Add(playerId);
        }

        // The point is passed: the eye sleeps for good; shots already flying still land.
        public void Finish() {
            _cycle.Finish();
            _redJudge.EndRed();
            _intruderWatch.Clear();
            for (int i = _shots.Count - 1; i >= 0; i--) {
                if (_shots[i].HasLeft == false)
                    _shots.RemoveAt(i);
            }

            LookTargetId = string.Empty;
            HasSignalChanged = true;
            HaveCirclesChanged = true;
        }

        private void TickSignal(double now, IReadOnlyList<PoiEyeWalker> walkers) {
            PoiEyeSignal before = _cycle.Signal;
            if (_cycle.Tick(now, IsAnyoneOnPath(walkers)) == false)
                return;

            HasSignalChanged = true;
            if (before == PoiEyeSignal.Red) {
                HaveCirclesChanged |= _redJudge.Circles.Count > 0;
                _redJudge.EndRed();
            }

            if (_cycle.Signal == PoiEyeSignal.Red)
                _redJudge.BeginRed(_cycle.StartedAt + _settings.CircleDelaySeconds, walkers);
        }

        private void TickRed(double now, Vector3 eyeLocal, IReadOnlyList<PoiEyeWalker> walkers) {
            if (_cycle.Signal != PoiEyeSignal.Red)
                return;

            HaveCirclesChanged |= _redJudge.TryPlaceCircles(now, walkers);
            HaveCirclesChanged |= _redJudge.Prune(walkers);
            for (int i = 0; i < _reports.Count; i++) {
                if (_redJudge.Catch(_reports[i]) == false)
                    continue;

                HaveCirclesChanged = true;
                Shoot(_reports[i], now, eyeLocal, walkers);
            }
        }

        private void TickIntruders(double now, Vector3 eyeLocal, IReadOnlyList<PoiEyeWalker> walkers) {
            if (_intruderWatch.Tick(now, _settings.AimSeconds, walkers, out string shotId))
                Shoot(shotId, now, eyeLocal, walkers);
        }

        private void Shoot(string targetId, double now, Vector3 eyeLocal, IReadOnlyList<PoiEyeWalker> walkers) {
            TryFind(walkers, targetId, out PoiEyeWalker target);
            PoiEyeShot shot = new(targetId, now + _settings.FlashSeconds, eyeLocal, target.Local);
            _shots.Add(shot);
            _newShots.Add(shot);
            LookTargetId = targetId;
        }

        private void FlyShots(double now, float deltaSeconds, Vector3 eyeLocal, IReadOnlyList<PoiEyeWalker> walkers) {
            for (int i = _shots.Count - 1; i >= 0; i--) {
                PoiEyeShot shot = _shots[i];
                if (TryFind(walkers, shot.TargetId, out PoiEyeWalker target) && target.IsAlive)
                    shot.Follow(target.Local);

                if (shot.Fly(now, _settings.ShotSpeed, deltaSeconds) == false)
                    continue;

                _shots.RemoveAt(i);
                Land(shot, eyeLocal, walkers);
            }
        }

        // Everyone the blast may reach is marked now, before its wave pushes anyone.
        private void Land(PoiEyeShot shot, Vector3 eyeLocal, IReadOnlyList<PoiEyeWalker> walkers) {
            Vector3 center = shot.TargetPlace + TowardEye(shot.TargetPlace, eyeLocal) * _settings.BlastAheadDistance;
            _hits.Add(new PoiEyeHit(shot.TargetId, center));
            _intruderWatch.OnShotLanded(shot.TargetId);
            for (int i = 0; i < walkers.Count; i++) {
                if (Vector3.Distance(walkers[i].Local, center) <= _settings.WaveReach)
                    HaveCirclesChanged |= _redJudge.Release(walkers[i].Id);
            }
        }

        private static Vector3 TowardEye(Vector3 from, Vector3 eyeLocal) {
            Vector3 flat = eyeLocal - from;
            flat.y = 0f;
            return flat.sqrMagnitude > 0f ? flat.normalized : Vector3.zero;
        }

        private static bool IsAnyoneOnPath(IReadOnlyList<PoiEyeWalker> walkers) {
            for (int i = 0; i < walkers.Count; i++) {
                if (walkers[i].IsAlive && walkers[i].IsOnPath)
                    return true;
            }

            return false;
        }

        private static bool TryFind(IReadOnlyList<PoiEyeWalker> walkers, string id, out PoiEyeWalker walker) {
            walker = default;
            for (int i = 0; i < walkers.Count; i++) {
                if (walkers[i].Id != id)
                    continue;

                walker = walkers[i];
                return true;
            }

            return false;
        }
    }
}
