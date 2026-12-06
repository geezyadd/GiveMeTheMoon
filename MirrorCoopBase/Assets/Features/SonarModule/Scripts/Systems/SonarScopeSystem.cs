using System;
using System.Collections.Generic;
using Features.ShipModule.Scripts;
using Features.SonarModule.Contracts;
using Features.SonarModule.Data;
using Features.SonarModule.Data.Generated;
using Features.SonarModule.Scripts.Configurations;
using Features.SonarModule.Scripts.Core;
using UnityEngine;
using Zenject;

namespace Features.SonarModule.Scripts.Systems {
    // The ping game on the navigator's peer: a ping takes the contacts in range from this peer's own data, the wave
    // runs out from the ship and lights each one as it passes, the echoes fade, and every frame the scope gets the
    // echoes laid out around the ship's nose (the biggest first), its heading and the station's bearing. Nothing of
    // it goes over the network. The radar tier in the socket (ISonarProfileService) decides what a ping finds, whether
    // it pings on its own, whether still echoes stay as a memory and whether the course line and the ETA are shown.
    public sealed class SonarScopeSystem : IInitializable, IDisposable, ITickable {
        private const float WAVE_GONE = -1f;
        private const float WAVE_END_SHARE = 1f;
        private const float MIN_MOVING_SPEED = 1f;
        private const float SPEED_SMOOTHING = 4f;

        private readonly SonarScopeModel _sonarScopeModel;
        private readonly SonarConsoleRequests _sonarConsoleRequests;
        private readonly IReadOnlySonarConsoleModel _sonarConsoleModel;
        private readonly IShipClientBindingModel _shipClientBindingModel;
        private readonly ISonarContactService _sonarContactService;
        private readonly ISonarRangeService _sonarRangeService;
        private readonly ISonarPingRule _sonarPingRule;
        private readonly ISonarScopeLayout _sonarScopeLayout;
        private readonly ISonarBearingService _sonarBearingService;
        private readonly ISonarCondition _sonarCondition;
        private readonly SonarConfiguration _sonarConfiguration;
        private readonly ISonarProfileService _sonarProfileService;
        private readonly List<SonarContact> _unlitContacts = new();
        private readonly List<ISonarLiveContactSource> _liveContactSources;
        private readonly List<SonarContact> _liveContacts = new();
        private SonarRadarProfile _profile;
        private Vector3 _lastShipPosition;
        private bool _hasLastShipPosition;
        private float _shipSpeed;

        public SonarScopeSystem(
            SonarScopeModel sonarScopeModel,
            SonarConsoleRequests sonarConsoleRequests,
            IReadOnlySonarConsoleModel sonarConsoleModel,
            IShipClientBindingModel shipClientBindingModel,
            ISonarContactService sonarContactService,
            ISonarRangeService sonarRangeService,
            ISonarPingRule sonarPingRule,
            ISonarScopeLayout sonarScopeLayout,
            ISonarBearingService sonarBearingService,
            ISonarCondition sonarCondition,
            SonarConfiguration sonarConfiguration,
            ISonarProfileService sonarProfileService,
            List<ISonarLiveContactSource> liveContactSources) {
            _sonarProfileService = sonarProfileService;
            _liveContactSources = liveContactSources;
            _sonarScopeModel = sonarScopeModel;
            _sonarConsoleRequests = sonarConsoleRequests;
            _sonarConsoleModel = sonarConsoleModel;
            _shipClientBindingModel = shipClientBindingModel;
            _sonarContactService = sonarContactService;
            _sonarRangeService = sonarRangeService;
            _sonarPingRule = sonarPingRule;
            _sonarScopeLayout = sonarScopeLayout;
            _sonarBearingService = sonarBearingService;
            _sonarCondition = sonarCondition;
            _sonarConfiguration = sonarConfiguration;
        }

        public void Initialize() {
            _sonarConsoleRequests.OnPingRequested += OnPingRequested;
            _sonarScopeModel.OnOpenChanged += OnScopeOpenChanged;
        }

        public void Dispose() {
            _sonarConsoleRequests.OnPingRequested -= OnPingRequested;
            _sonarScopeModel.OnOpenChanged -= OnScopeOpenChanged;
        }

        public void Tick() {
            ShipBase ship = _shipClientBindingModel.Ship;
            if (_sonarScopeModel.IsOpen == false || ship == null)
                return;

            _profile = _sonarProfileService.GetProfile();
            float now = Time.time;
            Vector3 shipPosition = ship.transform.position;
            UpdateShipSpeed(shipPosition);
            if (_profile.IsAutoSweep)
                OnPingRequested();

            float range = _sonarRangeService.GetRangeMeters();
            float waveShare = _sonarPingRule.GetWaveShare(now, _sonarScopeModel.LastPingAt);
            float shipYaw = ship.transform.eulerAngles.y;
            LightReachedContacts(shipPosition, range, waveShare, now);
            RemoveFadedEchoes(now);
            LayOutBlips(shipPosition, shipYaw, range, now);
            bool isWaveRunning = waveShare <= WAVE_END_SHARE;
            SonarScopeBearings bearings = _sonarBearingService.GetBearings(shipPosition, shipYaw, range);
            _sonarScopeModel.CommitFrame(new SonarScopeFrame(
                range,
                isWaveRunning ? waveShare : WAVE_GONE,
                _sonarPingRule.GetCooldownShare(now, _sonarScopeModel.LastPingAt),
                _sonarCondition.IsWorking,
                _sonarConsoleModel.Marks.Count,
                _sonarConfiguration.MarkLimit,
                bearings,
                _profile.DisplayName,
                GetCourseShare(range),
                GetEtaSeconds(bearings)));
        }

        // Measured from the ship's own movement on this peer, so a client sees the same speed as the host.
        private void UpdateShipSpeed(Vector3 shipPosition) {
            float deltaTime = Time.deltaTime;
            if (_hasLastShipPosition && deltaTime > 0f) {
                Vector3 step = shipPosition - _lastShipPosition;
                step.y = 0f;
                float speed = step.magnitude / deltaTime;
                _shipSpeed = Mathf.Lerp(_shipSpeed, speed, Mathf.Clamp01(deltaTime * SPEED_SMOOTHING));
            }

            _lastShipPosition = shipPosition;
            _hasLastShipPosition = true;
        }

        private float GetCourseShare(float range) {
            if (_profile.ShowsCourse == false || _shipSpeed < MIN_MOVING_SPEED || range <= 0f)
                return 0f;

            return Mathf.Clamp01(_shipSpeed * _sonarConfiguration.CourseSeconds / range);
        }

        private float GetEtaSeconds(SonarScopeBearings bearings) {
            if (_profile.ShowsCourse == false || bearings.HasStation == false || _shipSpeed < MIN_MOVING_SPEED)
                return -1f;

            return bearings.StationDistanceMeters / _shipSpeed;
        }

        private void LightReachedContacts(Vector3 shipPosition, float range, float waveShare, float now) {
            for (int i = _unlitContacts.Count - 1; i >= 0; i--) {
                SonarContact contact = _unlitContacts[i];
                float share = Mathf.Min(_sonarScopeLayout.GetDistanceShare(shipPosition, contact.Position, range), WAVE_END_SHARE);
                if (share > waveShare)
                    continue;

                LightEcho(new SonarEcho(contact, now));
                _unlitContacts.RemoveAt(i);
            }

            if (waveShare > WAVE_END_SHARE)
                _unlitContacts.Clear();
        }

        // A contact pinged again replaces its old echo, so it never shows twice.
        private void LightEcho(SonarEcho echo) {
            IReadOnlyList<SonarEcho> echoes = _sonarScopeModel.Echoes;
            for (int i = 0; i < echoes.Count; i++) {
                if (echoes[i].Contact.Id != echo.Contact.Id)
                    continue;

                _sonarScopeModel.ReplaceEchoAt(i, echo);
                return;
            }

            _sonarScopeModel.AddEcho(echo);
        }

        private void RemoveFadedEchoes(float now) {
            IReadOnlyList<SonarEcho> echoes = _sonarScopeModel.Echoes;
            for (int i = echoes.Count - 1; i >= 0; i--) {
                if (GetEchoAlpha(now, echoes[i]) <= 0f)
                    _sonarScopeModel.RemoveEchoAt(i);
            }
        }

        // A radar with a memory keeps still echoes dim instead of letting them go; a moving one always fades.
        private float GetEchoAlpha(float now, SonarEcho echo) {
            float alpha = _sonarPingRule.GetEchoAlpha(now, echo.LitAt);
            bool isRemembered = _profile != null && _profile.KeepsEchoes && echo.Contact.Kind != null && echo.Contact.Kind.IsMovingThreat == false;
            return isRemembered ? Mathf.Max(alpha, _sonarConfiguration.EchoMemoryAlpha) : alpha;
        }

        private void LayOutBlips(Vector3 shipPosition, float shipYaw, float range, float now) {
            _sonarScopeModel.BeginFrame();
            IReadOnlyList<SonarEcho> echoes = _sonarScopeModel.Echoes;
            for (int i = 0; i < echoes.Count; i++) {
                SonarContact contact = echoes[i].Contact;
                if (_sonarScopeLayout.TryPlace(shipPosition, shipYaw, contact.Position, range, contact.Kind.IsShownBeyondRange, out Vector2 scopePosition) == false)
                    continue;

                float alpha = GetEchoAlpha(now, echoes[i]);
                _sonarScopeModel.AddBlip(new SonarBlip(contact.Id, contact.Kind, scopePosition, contact.Radius / range, alpha, IsMarked(contact.Id)));
            }

            LayOutLiveThreats(shipPosition, shipYaw, range);
            _sonarScopeModel.SortBlipsBySize();
        }

        // A radar that shows threats draws the fast movers where they are this frame, with no ping.
        private void LayOutLiveThreats(Vector3 shipPosition, float shipYaw, float range) {
            if (_profile == null || _profile.ShowsThreats == false || _sonarCondition.IsWorking == false)
                return;

            _liveContacts.Clear();
            for (int i = 0; i < _liveContactSources.Count; i++)
                _liveContactSources[i].CollectLiveContacts(shipPosition, range, _liveContacts);

            for (int i = 0; i < _liveContacts.Count; i++) {
                SonarContact contact = _liveContacts[i];
                if (_profile.Shows(contact.Kind) == false
                    || _sonarScopeLayout.TryPlace(shipPosition, shipYaw, contact.Position, range, false, out Vector2 scopePosition) == false)
                    continue;

                _sonarScopeModel.AddBlip(new SonarBlip(contact.Id, contact.Kind, scopePosition, contact.Radius / range, 1f, false));
            }
        }

        private bool IsMarked(string contactId) {
            IReadOnlyList<SonarMark> marks = _sonarConsoleModel.Marks;
            for (int i = 0; i < marks.Count; i++) {
                if (marks[i].ContactId == contactId)
                    return true;
            }

            return false;
        }

        // A broken radar still pings and still cools down, but its wave finds nothing.
        private void OnPingRequested() {
            ShipBase ship = _shipClientBindingModel.Ship;
            float now = Time.time;
            bool canPing = _sonarScopeModel.IsOpen && ship != null && _sonarPingRule.CanPing(now, _sonarScopeModel.LastPingAt);
            if (canPing == false)
                return;

            _sonarScopeModel.StartPing(now);
            if (_sonarCondition.IsWorking) {
                _sonarContactService.CollectContacts(ship.transform.position, _sonarRangeService.GetRangeMeters(), _unlitContacts);
                SonarRadarProfile profile = _profile ?? _sonarProfileService.GetProfile();
                _unlitContacts.RemoveAll(contact => profile.Shows(contact.Kind) == false);
            }
            else
                _unlitContacts.Clear();
        }

        private void OnScopeOpenChanged() {
            _unlitContacts.Clear();
            _hasLastShipPosition = false;
            _shipSpeed = 0f;
        }
    }
}
