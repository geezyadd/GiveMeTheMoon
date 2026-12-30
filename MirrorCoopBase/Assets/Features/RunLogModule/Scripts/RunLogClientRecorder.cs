using System;
using System.Collections.Generic;
using Features.PlayerLifeModule.Scripts;
using Features.PlayerProfileModule.Data;
using Features.ShipModule.Scripts.Overboard;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.RunLogModule {
    // A client that is not the host writes its own log of the run: the same checks of every player's body as this client
    // sees it, the errors, where everyone is every half a minute. The progression is in the host's log; "server_time" on
    // the first line of both puts them on one clock.
    public sealed class RunLogClientRecorder : ITickable, IDisposable {
        private const float STATUS_SECONDS = 30f;

        private readonly RunLog _log;
        private readonly RunLogHeader _header;
        private readonly RunLogErrors _errors;
        private readonly RunLogProblemTally _problems;
        private readonly UpgradeRunModel _run;
        private readonly IPlayerBodyRegistry _bodies;
        private readonly OverboardAreas _areas;
        private readonly IShipOverboardQuery _overboard;
        private readonly Dictionary<PlayerLifeBody, RunLogBodyChecks> _checks = new();
        private readonly List<PlayerLifeBody> _gone = new();
        private bool _isOn;
        private int _runNumber;
        private float _nextStatus;
        private int _frames;

        public RunLogClientRecorder(RunLog log, RunLogHeader header, RunLogErrors errors, RunLogProblemTally problems,
            UpgradeRunModel run, IPlayerBodyRegistry bodies, OverboardAreas areas, IShipOverboardQuery overboard) {
            _log = log;
            _header = header;
            _errors = errors;
            _problems = problems;
            _run = run;
            _bodies = bodies;
            _areas = areas;
            _overboard = overboard;
        }

        public void Dispose() =>
            End();

        public void Tick() {
            bool isOn = NetworkServer.active == false && NetworkClient.active && _run.IsOn;
            if (isOn == false || _run.Run != _runNumber)
                End();

            if (isOn == false)
                return;

            if (_isOn == false)
                Begin();

            _frames++;
            ForgetGone();
            bool isStatusDue = Time.unscaledTime >= _nextStatus;
            foreach (PlayerLifeBody body in _bodies.ClientBodies)
                Watch(body, isStatusDue);

            if (isStatusDue == false)
                return;

            _log.Write("status_client", $"ping={NetworkTime.rtt * 1000d:0} fps={_frames / STATUS_SECONDS:0} problems={_problems.Total}");
            _nextStatus = Time.unscaledTime + STATUS_SECONDS;
            _frames = 0;
        }

        private void Begin() {
            _isOn = true;
            _runNumber = _run.Run;
            _nextStatus = Time.unscaledTime + STATUS_SECONDS;
            _frames = 0;
            _log.Open("client");
            _errors.Begin();
            _header.WriteStart("client");
        }

        private void End() {
            if (_isOn == false)
                return;

            _isOn = false;
            foreach (RunLogBodyChecks checks in _checks.Values)
                checks.Dispose();

            _checks.Clear();
            _errors.End();
            _log.Write("summary_problems", $"total={_problems.Total}{_problems.Format()}");
            _log.Write("run_ended", $"minutes={_log.Seconds / 60f:0.0}");
            _log.Close();
        }

        private void Watch(PlayerLifeBody body, bool isStatusDue) {
            // The key comes with the player's models, a moment after the body.
            if (body == null || body.Life == null || body.Key.IsEmpty)
                return;

            bool isNew = _checks.TryGetValue(body, out RunLogBodyChecks checks) == false;
            if (isNew) {
                checks = new RunLogBodyChecks(_log, body, _areas, _overboard);
                _checks.Add(body, checks);
            }

            if (isNew || isStatusDue)
                Introduce(body);

            checks.Step(Time.deltaTime);
            if (isStatusDue)
                WriteStatus(body);
        }

        private void Introduce(PlayerLifeBody body) {
            if (body.TryGetComponent(out IPlayerProfileSource profile) && profile.Model != null)
                _log.Introduce(body.Key, profile.Model.DisplayName);
        }

        private void WriteStatus(PlayerLifeBody body) {
            Vector3 place = body.transform.position;
            _log.Write("status", body.Key, $"me={body.isLocalPlayer} life={body.LifeState} drifting={_overboard.IsOverboard(body.netIdentity)} capsule={place.x:0.0}/{place.y:0.0}/{place.z:0.0}");
        }

        private void ForgetGone() {
            foreach (PlayerLifeBody body in _checks.Keys)
                if (body == null)
                    _gone.Add(body);

            foreach (PlayerLifeBody body in _gone) {
                _checks[body].Dispose();
                _checks.Remove(body);
            }

            _gone.Clear();
        }
    }
}
