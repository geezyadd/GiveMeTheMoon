#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using Features.DebugModule.Contracts;
using Features.DiveModule.Continuation;
using Features.DiveModule.Progress.Generated;
using Features.DiveModule.Sectors;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Debugging {
    // Debug only, on the host: says in a small window that the crew has cleared the most of a sector, and how long it took.
    public sealed class DiveSectorClearedDebugSystem : IInitializable, IDisposable, ITickable {
        private const float SECONDS_BETWEEN_COUNTS = 1f;

        private readonly DiveSectorRocks _rocks;
        private readonly DiveSectorJump _jump;
        private readonly DiveSectorsConfiguration _sectors;
        private readonly DiveContinuationModel _continuation;
        private readonly IReadOnlyDiveProgressModel _progress;
        private readonly IDebugNotices _notices;
        private readonly IRunLog _runLog;

        // Null while there is no dive.
        private int[] _laidOut;
        private bool[] _isTold;
        private float _since;
        private float _nextCount;

        public DiveSectorClearedDebugSystem(DiveSectorRocks rocks, DiveSectorJump jump, DiveSectorsConfiguration sectors,
            DiveContinuationModel continuation, IReadOnlyDiveProgressModel progress, IDebugNotices notices, IRunLog runLog) {
            _rocks = rocks;
            _jump = jump;
            _sectors = sectors;
            _continuation = continuation;
            _progress = progress;
            _notices = notices;
            _runLog = runLog;
        }

        public void Initialize() =>
            _jump.OnJumped += OnJumped;

        public void Dispose() =>
            _jump.OnJumped -= OnJumped;

        public void Tick() {
            if (NetworkServer.active == false || _rocks.IsReady == false || _progress.IsAvailable == false) {
                _laidOut = null;
                return;
            }

            if (_laidOut != null && Time.time < _nextCount)
                return;

            _nextCount = Time.time + SECONDS_BETWEEN_COUNTS;
            int[] left = _rocks.CountMoney();
            bool isFirst = _laidOut == null;
            if (isFirst)
                Begin(left);

            for (int i = 0; i < left.Length; i++) {
                float cleared = DiveSectorClearedRule.ShareCleared(left[i], WholeOf(i));
                if (_isTold[i] || cleared < _sectors.ClearedShare)
                    continue;

                _isTold[i] = true;
                // A saved run that goes on has told of these already.
                if (isFirst == false)
                    Tell(i, cleared);
            }
        }

        private void Begin(int[] laidOut) {
            _laidOut = laidOut;
            _isTold = new bool[laidOut.Length];
            _since = Time.time;
        }

        // What was there before the first rock was broken. A saved field is no longer whole: what the sector is meant to hold.
        private float WholeOf(int sector) =>
            _continuation.IsContinued
                ? _sectors.Sectors[sector].MoneyPerPlayer * _sectors.CrewFactor(_progress.Crew)
                : _laidOut[sector];

        private void Tell(int sector, float cleared) {
            TimeSpan took = TimeSpan.FromSeconds(Time.time - _since);
            _since = Time.time;
            _notices.Show($"Sector {_sectors.Sectors[sector].Name}\n{cleared * 100f:0} % cleared in {(int)took.TotalMinutes}:{took.Seconds:00}, experience {_progress.Experience}");
            _runLog.Write("sector_cleared", $"sector={sector + 1} share={cleared:0.00} seconds={took.TotalSeconds:0} experience={_progress.Experience} earned={_progress.Earned}");
        }

        private void OnJumped(int sector) {
            _since = Time.time;
            for (int i = 0; _laidOut != null && i < sector; i++)
                _isTold[i] = true;
        }
    }
}
#endif
