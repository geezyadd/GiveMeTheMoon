using Features.CharacterMovableModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.ShipModule.Scripts.Overboard;
using UnityEngine;

namespace Features.RunLogModule {
    // Server: when a player's weightlessness begins and ends and how a somersault went, a line each.
    public sealed class RunLogBodyEvents {
        private readonly RunLog _log;
        private readonly PlayerLifeBody _body;
        private readonly CharacterMovableBase _movable;
        private readonly OverboardAreas _areas;

        private bool _wasDrifting;
        private float _driftSeconds;
        private bool _wasFlipping;
        private float _flipSeconds;
        private float _flipSpeed;

        public RunLogBodyEvents(RunLog log, PlayerLifeBody body, OverboardAreas areas) {
            _log = log;
            _body = body;
            _areas = areas;
            _movable = body.GetComponent<CharacterMovableBase>();
        }

        public void Step(Vector3 centre, bool isDrifting, float deltaTime) {
            StepDrift(centre, isDrifting, deltaTime);
            StepFlip(deltaTime);
        }

        private void StepDrift(Vector3 centre, bool isDrifting, float deltaTime) {
            _driftSeconds += deltaTime;
            if (isDrifting == _wasDrifting)
                return;

            _wasDrifting = isDrifting;
            Vector3 place = _movable.DrivenBody.Position;
            Vector3 offset = place - centre;
            float speed = _movable.DrivenBody.Velocity.magnitude;
            if (isDrifting)
                _log.Write("drift_began", _body.Key, $"over_floor={_areas.IsOverFloor(place)} distance={offset.magnitude:0} height={offset.y:0.0} speed={speed:0.0}");
            else
                _log.Write("drift_over", _body.Key, $"seconds={_driftSeconds:0.0} over_floor={_areas.IsOverFloor(place)} distance={offset.magnitude:0} height={offset.y:0.0} speed={speed:0.0}");

            _driftSeconds = 0f;
        }

        private void StepFlip(float deltaTime) {
            bool isFlipping = _movable.IsFlipping;
            if (isFlipping && _wasFlipping == false) {
                _flipSeconds = 0f;
                _flipSpeed = _movable.DrivenBody.Velocity.magnitude;
            } else if (isFlipping) {
                _flipSeconds += deltaTime;
            } else if (_wasFlipping) {
                _log.Write("somersault", _body.Key, $"seconds={_flipSeconds:0.00} speed={_flipSpeed:0.0} landed={_movable.FloorLanding.IsLanded}");
            }

            _wasFlipping = isFlipping;
        }
    }
}
