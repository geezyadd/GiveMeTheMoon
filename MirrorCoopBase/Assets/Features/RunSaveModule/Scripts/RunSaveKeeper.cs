using System;
using System.Linq;
using Features.DiveModule;
using Features.DiveModule.Continuation;
using Features.DiveModule.Opening;
using Features.DiveModule.Places;
using Features.RunLogModule.Contracts;
using Features.RunSaveModule.Data;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.RunSaveModule {
    // Stands in the dive scene and works on the host whose session has a slot (RunSaveSession): reads the slot's run before
    // the scene lays out its field, gives the crew back what it had once the run is on, and from then on writes the run
    // every so often and after every purchase.
    public sealed class RunSaveKeeper : MonoBehaviour {
        [SerializeField] private DiveOpening _opening;
        [SerializeField] private DiveAirIslands _islands;
        [SerializeField] private RunSaveCrew _crew;
        [SerializeField] private RunSavePlayers _players;

        private RunSaveSession _session;
        private RunSaveSlots _slots;
        private RunSaveConfiguration _configuration;
        private DiveFieldCapture _fieldCapture;
        private IRunLog _runLog;
        private string[] _rockClasses;
        private RunSaveData _loaded;
        private bool _isRunOn;
        private float _playedSeconds;
        private float _saveIn;
        private long _seenBalance;

        [Inject]
        private void InjectDependencies(RunSaveSession session, RunSaveSlots slots, RunSaveConfiguration configuration,
            DiveFieldCapture fieldCapture, DiveContinuationModel continuation, DiveAsteroidFieldConfiguration field, IRunLog runLog) {
            _session = session;
            _slots = slots;
            _configuration = configuration;
            _fieldCapture = fieldCapture;
            _runLog = runLog;
            _rockClasses = field.SizeClasses.Select(sizeClass => sizeClass.Name).ToArray();
            continuation.Field = null;
            if (NetworkServer.active && _session.IsOn && _session.IsNew == false
                && _slots.TryLoad(_session.Slot, out _loaded))
                continuation.Field = RunSaveFieldCodec.Unpack(_loaded.Field, _loaded.RockClasses, _rockClasses);
        }

        private void Update() {
            if (NetworkServer.active == false || _session == null || _session.IsOn == false || _opening.IsOver == false)
                return;

            if (_isRunOn == false)
                ServerBegin();

            _players.ServerRestoreArrived();
            _playedSeconds += Time.unscaledDeltaTime;
            _saveIn -= Time.unscaledDeltaTime;
            // Income comes all the time (the drones), only money spent is worth a save of its own.
            if (_crew.Balance < _seenBalance)
                _saveIn = Mathf.Min(_saveIn, _configuration.SaveAfterPurchaseSeconds);
            _seenBalance = _crew.Balance;

            if (_saveIn <= 0f && _slots.IsWriting == false)
                ServerSave();
        }

        private void ServerBegin() {
            _isRunOn = true;
            _saveIn = _configuration.SaveEverySeconds;
            if (_loaded != null) {
                _playedSeconds = _loaded.PlayedSeconds;
                _crew.ServerRestore(_loaded);
                _players.ServerExpect(_loaded.Players);
                _runLog.Write("run_continued", $"slot={_session.Slot + 1} played={_playedSeconds:0}");
                _loaded = null;
            }

            _seenBalance = _crew.Balance;
        }

        private void ServerSave() {
            _saveIn = _configuration.SaveEverySeconds;
            var data = new RunSaveData { PlayedSeconds = _playedSeconds };
            _crew.ServerCapture(data);
            _players.ServerCapture(data);
            DiveSavedField field = _fieldCapture.Capture(_islands.Points);
            data.RockClasses.AddRange(_rockClasses);
            data.Field = RunSaveFieldCodec.Pack(field);
            _slots.Write(_session.Slot, data, new RunSaveSummary {
                SavedAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                PlayedSeconds = _playedSeconds,
                Balance = data.Balance,
                OpenTier = data.OpenTier,
                PlayerCount = data.Players.Count
            });
            _session.MarkSaved();
            _runLog.Write("run_saved", $"slot={_session.Slot + 1} rocks={field.Rocks.Count} bytes={data.Field.Length}");
        }
    }
}
