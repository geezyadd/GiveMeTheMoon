using Features.CharacterMovableModule.Scripts;
using Features.OxygenModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;

namespace Features.RunLogModule {
    // Server: the tank of a player whose visible body is in the air fills up.
    public sealed class RunLogAirCheck {
        private const float NOT_FILLING_SECONDS = 2f;
        private const float FULL_SLACK_SECONDS = 0.05f;

        private readonly RunLog _log;
        private readonly PlayerLifeBody _body;
        private readonly CharacterMovableBase _movable;
        private readonly PlayerOxygen _oxygen;
        private readonly AirZones _zones;
        private readonly OverboardAreas _areas;

        private RunLogCondition _condition;
        private float _lastAir;

        public RunLogAirCheck(RunLog log, PlayerLifeBody body, AirZones zones, OverboardAreas areas) {
            _log = log;
            _body = body;
            _zones = zones;
            _areas = areas;
            _movable = body.GetComponent<CharacterMovableBase>();
            _oxygen = body.GetComponent<PlayerOxygen>();
        }

        public void Step(float deltaTime) {
            if (_oxygen.Tank == null)
                return;

            float air = _oxygen.Tank.Oxygen;
            float tank = _oxygen.Tank.TankSeconds;
            bool isFilling = air > _lastAir || air >= tank - FULL_SLACK_SECONDS;
            _lastAir = air;
            Vector3 place = _movable.DrivenBody.Position;
            bool isWrong = isFilling == false && _body.LifeState == PlayerLifeState.Alive
                           && _zones.HasAir(place, _areas.IsOverFloor(place));
            RunLogConditionChange change = _condition.Step(isWrong, deltaTime, NOT_FILLING_SECONDS);
            if (change == RunLogConditionChange.Began)
                _log.Problem("air_not_filling", _body.Key, $"air={air:0.0}/{tank:0}");
            else if (change == RunLogConditionChange.Ended)
                _log.Write("problem_over", _body.Key, $"kind=air_not_filling seconds={_condition.Seconds:0.0}");
        }
    }
}
