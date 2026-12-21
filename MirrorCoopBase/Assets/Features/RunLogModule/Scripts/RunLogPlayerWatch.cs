using System;
using Features.DiveModule;
using Features.GrappleModule;
using Features.NetworkModelModule.Scripts;
using Features.OxygenModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using Features.UpgradeModule;
using Features.WeaponModule.Scripts.Core;
using Features.WeaponModule.Scripts.Network;
using UnityEngine;

namespace Features.RunLogModule {
    // Server: what one player does, read off its body every frame: trips from the platform, deaths and returns, a full
    // pocket, where the time goes, a sale as one line. It also runs the checks of that body and of its crystals.
    public sealed class RunLogPlayerWatch : IDisposable {
        private const string SOLD = "sold_worth";
        // A place is above or below the platform past this angle up or down from it: about a third of all directions
        // each way.
        private const float ELEVATION_DEGREES = 20f;
        // A jump farther than this in a frame is the server moving the body, not a flight, metres.
        private const float MOVED_METERS = 20f;
        // A sale goes crystal by crystal; it is over once nothing was sold for this long, seconds.
        private const float SALE_OVER_SECONDS = 1.5f;
        // A hop off the platform shorter than this is not a trip, seconds.
        private const float LEAST_TRIP_SECONDS = 1f;

        private readonly RunLog _log;
        private readonly RunLogCounters _counters;
        private readonly PlayerLifeBody _body;
        private readonly PlayerOxygen _oxygen;
        private readonly PlayerCrystals _crystals;
        private readonly PlayerUpgrades _upgrades;
        private readonly PlayerGrapple _grapple;
        private readonly WeaponHolderSync _weapon;
        private readonly OverboardAreas _areas;
        private readonly RunLogBodyChecks _bodyChecks;
        private readonly RunLogAirCheck _airCheck;
        private readonly RunLogBodyEvents _bodyEvents;

        private RunLogTrip _trip;
        private RunLogLedger _crystalLedger;
        private Vector3 _lastPosition;
        private bool _wasDead;
        private bool _wasFull;
        private float _deadSeconds;
        private bool _isSelling;
        private float _soldBefore;
        private float _lastSold;
        private float _saleQuietSeconds;

        public PlayerKey Key { get; }

        public RunLogPlayerWatch(RunLog log, RunLogCounters counters, PlayerLifeBody body, OverboardAreas areas,
            RunLogBodyChecks bodyChecks, RunLogAirCheck airCheck, RunLogBodyEvents bodyEvents) {
            _areas = areas;
            _bodyChecks = bodyChecks;
            _airCheck = airCheck;
            _bodyEvents = bodyEvents;
            _log = log;
            _counters = counters;
            _body = body;
            Key = body.Key;
            _oxygen = body.GetComponent<PlayerOxygen>();
            _crystals = body.GetComponent<PlayerCrystals>();
            _upgrades = body.GetComponent<PlayerUpgrades>();
            _grapple = body.GetComponent<PlayerGrapple>();
            _weapon = body.GetComponent<WeaponHolderSync>();
            _lastPosition = Position;
            _lastSold = counters.Total(Key.Id, SOLD);
        }

        private Vector3 Position => _crystals.Position;
        private float Air => _oxygen.Tank != null ? _oxygen.Tank.Oxygen : 0f;
        private float TankSeconds => _oxygen.Tank != null ? _oxygen.Tank.TankSeconds : 0f;

        public void Dispose() =>
            _bodyChecks.Dispose();

        public void Step(Vector3 centre, bool isOnPlatform, float deltaTime) {
            StepLife(centre, deltaTime);
            if (_wasDead == false) {
                StepTrip(centre, isOnPlatform, deltaTime);
                StepPocket(centre, deltaTime);
                StepTool(deltaTime);
            }

            StepSale(deltaTime);
            _bodyChecks.Step(deltaTime);
            _airCheck.Step(deltaTime);
            _bodyEvents.Step(centre, isOnPlatform == false, deltaTime);
            CheckCrystals(deltaTime);
            _lastPosition = Position;
        }

        public void WriteStatus(Vector3 centre, bool isOnPlatform) {
            Vector3 offset = Position - centre;
            _log.Write("status", Key, $"on_platform={isOnPlatform} distance={offset.magnitude:0} height={offset.y:0} air={Air:0}/{TankSeconds:0} pocket={_crystals.Carried}/{_crystals.Capacity} worth={_crystals.Worth} reach={_grapple.Reach:0} tool={ToolId()} ping={PingMilliseconds():0}{_counters.TakeRecent(Key.Id)}");
        }

        public void WriteSummary(UpgradeCatalog upgrades) {
            string levels = string.Empty;
            foreach (UpgradeDefinition upgrade in upgrades.Upgrades)
                levels += $" level_{upgrade.Id}={_upgrades.LevelOf(upgrade)}";

            _log.Write("summary_player", Key, $"tools={_upgrades.HandWeaponsBought}{levels}{_counters.FormatTotals(Key.Id)}");
        }

        private static string Elevation(Vector3 offset) {
            float degrees = Mathf.Asin(Mathf.Clamp(offset.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            return degrees > ELEVATION_DEGREES ? "above" : degrees < -ELEVATION_DEGREES ? "below" : "level";
        }

        private void StepLife(Vector3 centre, float deltaTime) {
            bool isDead = _body.LifeState == PlayerLifeState.Dead;
            _deadSeconds += isDead ? deltaTime : 0f;
            if (isDead == _wasDead)
                return;

            _wasDead = isDead;
            if (isDead == false) {
                _log.Write("respawned", Key, $"dead_seconds={_deadSeconds:0.0}");
                return;
            }

            _deadSeconds = 0f;
            _log.Count("deaths", Key);
            _areas.TryFindNearest(_lastPosition, false, out _, out float toPlatform);
            _log.Write("died", Key, $"why={_body.Life.LastDamageType} distance={Vector3.Distance(_lastPosition, centre):0} to_platform={toPlatform:0} least_air={_trip.LeastAir:0.0} trip_seconds={_trip.Seconds:0}");
            _trip = default;
        }

        private void StepTrip(Vector3 centre, bool isOnPlatform, float deltaTime) {
            if (isOnPlatform) {
                _log.Count("platform_s", Key, deltaTime);
                if (_trip.Seconds >= LEAST_TRIP_SECONDS)
                    _log.Write("trip", Key, $"seconds={_trip.Seconds:0} farthest={_trip.Farthest:0} least_air={_trip.LeastAir:0.0} tank={TankSeconds:0} brought={_crystals.Worth - _trip.WorthAtStart}");
                _trip = default;
                return;
            }

            if (_trip.IsOn == false) {
                _trip = RunLogTrip.Begin(_crystals.Worth);
                _log.Count("trips", Key);
            }

            Vector3 offset = Position - centre;
            _trip.Step(deltaTime, offset.magnitude, Air);
            _log.Count("out_s_" + Elevation(offset), Key, deltaTime);
            float moved = Vector3.Distance(Position, _lastPosition);
            if (moved < MOVED_METERS)
                _log.Count("flown_m", Key, moved);
        }

        private void StepPocket(Vector3 centre, float deltaTime) {
            bool isFull = _crystals.Carried >= _crystals.Capacity;
            if (isFull && _wasFull == false)
                _log.Write("pocket_full", Key, $"capacity={_crystals.Capacity} worth={_crystals.Worth} distance={Vector3.Distance(Position, centre):0}");

            if (isFull)
                _log.Count("pocket_full_s", Key, deltaTime);

            _wasFull = isFull;
        }

        private void StepTool(float deltaTime) {
            if (_weapon.Weapon != null && _weapon.IsTriggerHeld)
                _log.Count("used_s_" + ToolId(), Key, deltaTime);
        }

        private void StepSale(float deltaTime) {
            float sold = _counters.Total(Key.Id, SOLD);
            if (sold > _lastSold) {
                _soldBefore = _isSelling ? _soldBefore : _lastSold;
                _isSelling = true;
                _saleQuietSeconds = 0f;
                _lastSold = sold;
                return;
            }

            _saleQuietSeconds += deltaTime;
            if (_isSelling == false || _saleQuietSeconds < SALE_OVER_SECONDS)
                return;

            _isSelling = false;
            _log.Write("sold", Key, $"worth={sold - _soldBefore:0} total={sold:0}");
        }

        // The pocket holds what was mined and picked up, less what was sold and dropped.
        private void CheckCrystals(float deltaTime) {
            float written = _counters.Total(Key.Id, "got_worth") + _counters.Total(Key.Id, "picked_worth")
                            - _counters.Total(Key.Id, "dropped_worth") - _counters.Total(Key.Id, SOLD);
            if (_crystalLedger.TryFindDifference(_crystals.Worth, written, deltaTime, out double difference))
                _log.Problem("crystals_mismatch", Key, $"unexplained={difference:0} pocket={_crystals.Worth}");
        }

        private double PingMilliseconds() =>
            _body.connectionToClient != null ? _body.connectionToClient.rtt * 1000d : 0d;

        private string ToolId() {
            IWeapon weapon = _weapon.Weapon;
            return weapon != null ? weapon.Definition.Id : "none";
        }
    }
}
