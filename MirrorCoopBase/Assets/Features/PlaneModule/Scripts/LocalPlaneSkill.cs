using Features.HintModule.Contracts;
using Features.UpgradeModule;
using Mirror;
using UnityEngine;

namespace Features.PlaneModule {
    // The plane skill on the pilot's own peer: the boost they have left, and what the HUD tile and the hints say.
    public sealed class LocalPlaneSkill {
        private readonly PlaneConfiguration _configuration;
        private readonly LocalPlaneSkillModel _model;
        private readonly IUpgradeLevels _upgrades;
        private readonly PlaneBoostTank _boost;
        private readonly PlaneHints _hints;
        private int _shownRide = -1;
        private bool _isShownOn;
        private bool _isFlying;

        private PlaneSkillSettings Settings => _configuration.Skill;

        public LocalPlaneSkill(PlaneConfiguration configuration, LocalPlaneSkillModel model, FlightHintModel hints, IUpgradeLevels upgrades) {
            _configuration = configuration;
            _model = model;
            _upgrades = upgrades;
            _boost = new PlaneBoostTank(configuration.Skill);
            _hints = new PlaneHints(hints);
        }

        // A physics step in flight; true: the plane boosts.
        public bool StepBoost(bool isHeld, float deltaTime) =>
            _boost.Step(isHeld, deltaTime);

        // Every frame. The vehicle is null while the player does not fly.
        public void Show(PlaneRide ride, PlaneVehicle vehicle) {
            if (_shownRide != ride.Number || _isShownOn != ride.IsOn)
                ShowRide(ride);

            bool isFlying = vehicle != null;
            if (isFlying && _isFlying == false)
                _boost.Fill(_upgrades.ValueOf(Settings.BoostUpgrade));

            _isFlying = isFlying;
            _model.SetBoost(isFlying && _boost.IsThere, _boost.Share);
            if (isFlying)
                _hints.Show(vehicle.IsSpiralling == false, vehicle.Arms.RocketRack.HasRockets, _boost.IsThere);
            else
                _hints.Hide();
        }

        // The player is gone from this peer.
        public void End() {
            _hints.Hide();
            _model.SetBoost(false, 0f);
            _model.SetCooldown(0d, 0f);
        }

        private void ShowRide(PlaneRide ride) {
            _shownRide = ride.Number;
            _isShownOn = ride.IsOn;
            double toLocal = Time.timeAsDouble - NetworkTime.time;
            if (ride.IsOn)
                _model.SetUse(PlaneRideRule.TimeUpAt(ride, _configuration.Boarding.Seconds) + toLocal, ride.FlightSeconds);
            else
                _model.SetCooldown(PlaneRideRule.ReadyAt(ride, Settings.CooldownSeconds) + toLocal, Settings.CooldownSeconds);
        }
    }
}
