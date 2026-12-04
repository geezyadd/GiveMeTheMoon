using Features.CustomizationModule.Data.Generated;
using Features.CustomizationModule.Scripts.Configurations;
using Features.CustomizationModule.Scripts.Core;
using Features.NetworkModelModule.Scripts;
using Features.PlayerBodyModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.CustomizationModule.Scripts.Network {
    // The player's appearance bridge on the player prefab. Its owner wears the local pick at once and sends it to the
    // server (on joining, then on every change, at most once per send interval); every other peer paints this player
    // from the synced model, so a late joiner and a rejoin see the colours the server keeps for the player's key.
    public sealed class PlayerAppearance : PlayerAppearanceBridge, IPlayerAppearanceWriter {
        [SerializeField] private PlayerBodyColors _playerBodyColors;
        [SerializeField] private PlayerSteamPortrait _playerSteamPortrait;

        private LocalAppearanceModel _localAppearanceModel;
        private IPlayerAppearanceService _playerAppearanceService;
        private CustomizationPaletteConfiguration _customizationPaletteConfiguration;

        private bool _isOwnedHere;
        private bool _isSendPending;
        private float _nextSendTime;
        private IReadOnlyPlayerAppearanceModel _clientModel;

        [Inject]
        private void InjectDependencies(
            LocalAppearanceModel localAppearanceModel,
            IPlayerAppearanceService playerAppearanceService,
            CustomizationPaletteConfiguration customizationPaletteConfiguration) {
            _localAppearanceModel = localAppearanceModel;
            _playerAppearanceService = playerAppearanceService;
            _customizationPaletteConfiguration = customizationPaletteConfiguration;
        }

        private void Update() {
            if (_isSendPending == false || Time.time < _nextSendTime)
                return;

            SendLocalColors();
        }

        public override void OnStartClient() {
            base.OnStartClient();
            _playerSteamPortrait.Show(new PlayerKey(PlayerKeyId));
            _clientModel = Bound;
            if (_clientModel == null)
                return;

            _clientModel.OnChanged += OnSyncedAppearanceChanged;
            OnSyncedAppearanceChanged();
        }

        public override void OnStartLocalPlayer() {
            _isOwnedHere = true;
            _localAppearanceModel.OnChanged += OnLocalAppearanceChanged;
            PaintLocalColors();
            SendLocalColors();
        }

        public override void OnStopClient() {
            if (_clientModel != null)
                _clientModel.OnChanged -= OnSyncedAppearanceChanged;

            if (_isOwnedHere)
                _localAppearanceModel.OnChanged -= OnLocalAppearanceChanged;

            _playerSteamPortrait.Hide();
            _clientModel = null;
            _isOwnedHere = false;
            _isSendPending = false;
            base.OnStopClient();
        }

        private void PaintLocalColors() =>
            Paint(_localAppearanceModel.Colors.Skin, _localAppearanceModel.Colors.Suit);

        private void Paint(Color skin, Color suit) {
            _playerBodyColors.SetBodyColor(skin);
            _playerBodyColors.SetSuitColor(suit);
        }

        private void SendLocalColors() {
            _isSendPending = false;
            _nextSendTime = Time.time + _customizationPaletteConfiguration.SendIntervalSeconds;
            CmdChangeColors(_localAppearanceModel.Colors.Skin, _localAppearanceModel.Colors.Suit);
        }

        // The owner wears its own pick, not the synced one: a server echo of an older drag step must not pull it back.
        private void OnSyncedAppearanceChanged() {
            if (_isOwnedHere || _clientModel.IsChosen == false)
                return;

            Paint(_clientModel.SkinColor, _clientModel.SuitColor);
        }

        private void OnLocalAppearanceChanged() {
            PaintLocalColors();
            _isSendPending = true;
        }

        [Command]
        private void CmdChangeColors(Color skin, Color suit) =>
            _playerAppearanceService.ServerChangeColors(this, skin, suit);
    }
}
