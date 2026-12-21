using System;
using System.Collections.Generic;
using Features.DiveModule;
using Features.NetworkModelModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using Features.ShopModule.Scripts.Core;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.RunLogModule {
    // Server: begins the log with a run and ends it with a summary; in between it watches every player and writes their
    // status every half a minute. What only its own module knows (a purchase, a broken rock) is written from there.
    public sealed class RunLogRecorder : IInitializable, ITickable, IDisposable {
        private const float STATUS_SECONDS = 30f;

        private readonly RunLog _log;
        private readonly RunLogCounters _counters;
        private readonly RunLogHeader _header;
        private readonly RunLogErrors _errors;
        private readonly RunLogProblemTally _problems;
        private readonly RunLogPlayerWatchFactory _watchFactory;
        private readonly UpgradeRunModel _run;
        private readonly UpgradeCatalog _upgrades;
        private readonly IPlayerBodyRegistry _bodies;
        private readonly IShipOverboardQuery _overboard;
        private readonly ICrewWalletBindingModel _wallet;
        private readonly DiveFieldPlaceModel _place;
        private readonly Dictionary<PlayerLifeBody, RunLogPlayerWatch> _watches = new();
        private bool _isOn;
        private int _runNumber;
        private float _nextStatus;
        private long _balance;
        private RunLogLedger _moneyLedger;
        private int _frames;

        public RunLogRecorder(RunLog log, RunLogCounters counters, RunLogHeader header, UpgradeRunModel run,
            UpgradeCatalog upgrades, IPlayerBodyRegistry bodies, IShipOverboardQuery overboard,
            ICrewWalletBindingModel wallet, DiveFieldPlaceModel place, RunLogErrors errors, RunLogProblemTally problems,
            RunLogPlayerWatchFactory watchFactory) {
            _errors = errors;
            _problems = problems;
            _watchFactory = watchFactory;
            _log = log;
            _counters = counters;
            _header = header;
            _run = run;
            _upgrades = upgrades;
            _bodies = bodies;
            _overboard = overboard;
            _wallet = wallet;
            _place = place;
        }

        public void Initialize() =>
            _bodies.OnServerBodyRemoved += OnBodyRemoved;

        public void Dispose() {
            _bodies.OnServerBodyRemoved -= OnBodyRemoved;
            End();
        }

        public void Tick() {
            bool isOn = NetworkServer.active && _run.IsOn;
            if (isOn == false || _run.Run != _runNumber)
                End();

            if (isOn == false)
                return;

            if (_isOn == false)
                Begin();

            if (_wallet.IsBound)
                _balance = _wallet.Wallet.Balance;

            CheckMoney(Time.deltaTime);
            _frames++;

            bool isStatusDue = Time.unscaledTime >= _nextStatus;
            for (int i = 0; i < _bodies.ServerBodies.Count; i++)
                Watch(_bodies.ServerBodies[i], isStatusDue);

            if (isStatusDue == false)
                return;

            _nextStatus = Time.unscaledTime + STATUS_SECONDS;
            _log.Write("status_crew", $"balance={_balance} players={_watches.Count} fps={_frames / STATUS_SECONDS:0} problems={_problems.Total}");
            _frames = 0;
        }

        // The crew's money grows by what was sold and shrinks by what was bought.
        private void CheckMoney(float deltaTime) {
            float written = _counters.Sum("sold_worth") - _counters.Sum("spent");
            if (_moneyLedger.TryFindDifference(_balance, written, deltaTime, out double difference))
                _log.Problem("money_mismatch", default(PlayerKey), $"unexplained={difference:0} balance={_balance}");
        }

        private void Watch(PlayerLifeBody body, bool isStatusDue) {
            if (body == null || body.Life == null)
                return;

            if (_watches.TryGetValue(body, out RunLogPlayerWatch watch) == false) {
                _log.Introduce(body.Key, body.connectionToClient);
                watch = _watchFactory.Create(body);
                _watches.Add(body, watch);
                _log.Write("joined", body.Key, $"players={_watches.Count}");
            }

            bool isOnPlatform = _overboard.IsOverboard(body.netIdentity) == false;
            watch.Step(_place.Centre, isOnPlatform, Time.deltaTime);
            if (isStatusDue)
                watch.WriteStatus(_place.Centre, isOnPlatform);
        }

        private void Begin() {
            _isOn = true;
            _runNumber = _run.Run;
            _nextStatus = Time.unscaledTime + STATUS_SECONDS;
            _moneyLedger = default;
            _frames = 0;
            _log.Open("host");
            _errors.Begin();
            _header.Write();
        }

        private void End() {
            if (_isOn == false)
                return;

            _isOn = false;
            _errors.End();
            foreach (RunLogPlayerWatch watch in _watches.Values) {
                watch.WriteSummary(_upgrades);
                watch.Dispose();
            }

            _watches.Clear();
            _log.Write("summary_problems", $"total={_problems.Total}{_problems.Format()}");
            _log.Write("run_ended", $"minutes={_log.Seconds / 60f:0.0} balance={_balance}");
            _log.Close();
        }

        private void OnBodyRemoved(PlayerLifeBody body) {
            if (_watches.Remove(body, out RunLogPlayerWatch watch) == false)
                return;

            watch.Dispose();
            // The models of a player who is leaving may already be let go of: the counters are sure to be left.
            _log.Write("left", watch.Key, $"players={_watches.Count}{_counters.FormatTotals(watch.Key.Id)}");
        }
    }
}
