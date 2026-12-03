using System;
using System.Collections.Generic;
using Features.MvpModule;
using Features.NetworkModelModule.Scripts;
using Features.PlayerProfileModule.Data.Generated;
using Features.VoiceModule.Network;
using Features.VoiceModule.Speakers;

namespace Features.VoiceModule.Volume.UI {
    // A volume slider for each other player on this peer while the pause menu is open: the rows follow the players
    // who come and go, a slider sets VoiceVolumesModel at once.
    public sealed class VoiceVolumesPresenter : PresenterBehaviour<VoiceVolumesViewBase> {
        private const int SHORT_KEY_LENGTH = 4;

        private readonly VoiceBodiesModel _voiceBodiesModel;
        private readonly VoiceVolumesModel _voiceVolumesModel;
        private readonly VoiceVolumeSystem _voiceVolumeSystem;
        private readonly IReadOnlyPlayerProfileRegistry _playerProfileRegistry;
        private readonly Dictionary<PlayerKey, Row> _rows = new();

        public VoiceVolumesPresenter(
            VoiceBodiesModel voiceBodiesModel,
            VoiceVolumesModel voiceVolumesModel,
            VoiceVolumeSystem voiceVolumeSystem,
            IReadOnlyPlayerProfileRegistry playerProfileRegistry) {
            _voiceBodiesModel = voiceBodiesModel;
            _voiceVolumesModel = voiceVolumesModel;
            _voiceVolumeSystem = voiceVolumeSystem;
            _playerProfileRegistry = playerProfileRegistry;
        }

        protected override void OnViewEnabled() {
            _voiceBodiesModel.OnBodyAdded += OnBodyAdded;
            _voiceBodiesModel.OnBodyRemoved += OnBodyRemoved;
            foreach (PlayerVoice body in _voiceBodiesModel.Bodies)
                AddRow(body.Key);
        }

        protected override void OnViewDisabled() {
            _voiceBodiesModel.OnBodyAdded -= OnBodyAdded;
            _voiceBodiesModel.OnBodyRemoved -= OnBodyRemoved;
            ClearRows();
        }

        protected override void OnDisposed() {
            _voiceBodiesModel.OnBodyAdded -= OnBodyAdded;
            _voiceBodiesModel.OnBodyRemoved -= OnBodyRemoved;
            _rows.Clear();
        }

        private void OnBodyAdded(PlayerVoice body) =>
            AddRow(body.Key);

        private void OnBodyRemoved(PlayerVoice body) {
            if (_rows.Remove(body.Key, out Row row))
                row.Dispose(View);
        }

        private void AddRow(PlayerKey player) {
            if (_rows.ContainsKey(player))
                return;

            VoiceVolumeRow view = View.CreateRow();
            view.SetLabel(ReadName(player));
            view.SetValue(_voiceVolumeSystem.GetVolume(player));
            _rows.Add(player, new Row(view, volume => _voiceVolumesModel.Set(player, volume)));
        }

        private void ClearRows() {
            foreach (Row row in _rows.Values)
                row.Dispose(View);
            _rows.Clear();
        }

        // A player whose profile has not arrived yet is shown by the end of their key.
        private string ReadName(PlayerKey player) {
            if (_playerProfileRegistry.TryGet(player, out IReadOnlyPlayerProfileModel profile)
                && string.IsNullOrEmpty(profile.DisplayName) == false)
                return profile.DisplayName;

            string id = player.Id;
            return id.Length <= SHORT_KEY_LENGTH ? id : id.Substring(id.Length - SHORT_KEY_LENGTH);
        }

        private sealed class Row {
            private readonly VoiceVolumeRow _view;
            private readonly Action<float> _onValueChanged;

            public Row(VoiceVolumeRow view, Action<float> onValueChanged) {
                _view = view;
                _onValueChanged = onValueChanged;
                _view.OnValueChanged += _onValueChanged;
            }

            public void Dispose(VoiceVolumesViewBase view) {
                _view.OnValueChanged -= _onValueChanged;
                view.DestroyRow(_view);
            }
        }
    }
}
