using System;
using Features.AudioModule;
using Features.MvpModule;
using Features.OxygenModule.Scripts.Generated;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Features.OxygenModule.Scripts {
    // The local player sees and hears the air running out: the view goes dark (AirLossRule), the heart beats, silent
    // once they are dead and black a moment later (their limp body is seen first; at once after a faint) until they are back, and clears again. The HUD, drawn over the darkened picture, fades with it. Only where the dead come back by themselves: elsewhere they watch the others.
    public sealed class AirLossSystem : ITickable, IDisposable {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly PlayerRespawnModel _respawnModel;
        private readonly OxygenConfiguration _configuration;
        private readonly AirLossHeart _heart;
        private readonly HudVisibilityModel _hudVisibility;

        private PlayerLifeBody _body;
        private PlayerOxygen _oxygen;
        private AirLossView _view;
        private float _edges;
        private float _blackout;
        private float _deadSeconds;
        private float _faintedSeconds;
        private float _noAirSeconds;

        public AirLossSystem(IPlayerBodyRegistry playerBodyRegistry, PlayerRespawnModel respawnModel,
            OxygenConfiguration configuration, IAudioService audioService, HudVisibilityModel hudVisibility) {
            _hudVisibility = hudVisibility;
            _heart = new AirLossHeart(audioService, configuration.HeartSound);
            _playerBodyRegistry = playerBodyRegistry;
            _respawnModel = respawnModel;
            _configuration = configuration;
        }

        public void Dispose() {
            _heart.Dispose();
            _hudVisibility.Darkness = 0f;
            if (_view != null)
                Object.Destroy(_view.gameObject);
        }

        public void Tick() {
            ReadWanted(out float edges, out float blackout, out bool isDead);
            float step = _configuration.DarkenPerSecond * Time.deltaTime;
            float nextEdges = Mathf.MoveTowards(_edges, edges, step);
            float nextBlackout = Mathf.MoveTowards(_blackout, blackout, step);
            _heart.Show(isDead ? 0f : AirLossRule.HeartVolume(nextEdges, _configuration.LowEdges, _configuration.HeartStartVolume));
            if (nextEdges == _edges && nextBlackout == _blackout)
                return;

            _edges = nextEdges;
            _blackout = nextBlackout;
            if (_view == null) {
                _view = Object.Instantiate(_configuration.AirLossView);
                Object.DontDestroyOnLoad(_view.gameObject);
            }

            _view.Show(_edges, _blackout);
            _hudVisibility.Darkness = _blackout;
        }

        private void ReadWanted(out float edges, out float blackout, out bool isDead) {
            isDead = false;
            edges = 0f;
            blackout = 0f;
            if (_body != _playerBodyRegistry.LocalBody) {
                _body = _playerBodyRegistry.LocalBody;
                _oxygen = _body != null ? _body.GetComponent<PlayerOxygen>() : null;
            }

            IReadOnlyPlayerOxygenModel tank = _oxygen != null ? _oxygen.Tank : null;
            if (_respawnModel.IsOn == false || _body == null || _body.Life == null || tank == null ||
                tank.TankSeconds <= 0f)
                return;

            isDead = _body.LifeState == PlayerLifeState.Dead;
            _deadSeconds = isDead ? _deadSeconds + Time.deltaTime : 0f;
            if (_body.Life.IsFainted)
                _faintedSeconds += Time.deltaTime;
            else if (isDead == false)
                _faintedSeconds = 0f;
            _noAirSeconds = isDead == false && OxygenRule.IsEmpty(tank.Oxygen) ? _noAirSeconds + Time.deltaTime : 0f;
            edges = isDead
                ? 1f
                : AirLossRule.Edges(OxygenRule.Share(tank.Oxygen, tank.TankSeconds), _configuration.LowShare, _configuration.LowEdges);
            if (_body.Life.IsFainted) {
                blackout = AirLossRule.FaintBlackout(_faintedSeconds, _configuration.FaintSeconds,
                    _configuration.FaintBlackoutStart, _configuration.FaintBlackoutEnd);
                return;
            }

            bool isBlackedOut = isDead && (_faintedSeconds > 0f || _deadSeconds > _configuration.DeathBlackoutDelay);
            blackout = AirLossRule.Blackout(_noAirSeconds, _configuration.GraceSeconds,
                _configuration.MostBlackoutAlive, isBlackedOut);
        }
    }
}
