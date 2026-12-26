using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Where the feet of a standing body are while it turns: each stays on its place on the ground, then steps round to
    // the body, one foot at a time. A foot's place is how far it is turned from where the pose has it, degrees around the
    // body (minus: left of it).
    public sealed class TurnSteps {
        public const int Left = 0;
        public const int Right = 1;

        private const int NoFoot = -1;
        private const float TurnSpeedSmoothingSeconds = 0.08f;
        private const float LetGoSeconds = 0.08f;
        private const float StillDegreesPerSecond = 5f;

        private readonly float[] _degrees = new float[2];
        private int _steppingFoot = NoFoot;
        private float _stepFrom;
        private float _stepProgress;
        private float _stepHeight;
        private float _turnSpeed;
        private float _stillSeconds;

        public float GetDegrees(int foot) => _degrees[foot];

        // 0 on the ground, 1 at the top of a full step; a short one stays lower.
        public float GetLift(int foot) =>
            foot == _steppingFoot ? Mathf.Sin(_stepProgress * Mathf.PI) * _stepHeight : 0f;

        // turnedDegrees: how far the body turned in this step, to the right positive.
        public void Step(float turnedDegrees, bool isStanding, TurnStepSettings settings, float deltaTime) {
            if (deltaTime <= 0f)
                return;

            if (isStanding == false) {
                LetGo(deltaTime);
                return;
            }

            _turnSpeed = Mathf.Lerp(_turnSpeed, turnedDegrees / deltaTime,
                1f - Mathf.Exp(-deltaTime / TurnSpeedSmoothingSeconds));
            _stillSeconds = Mathf.Abs(_turnSpeed) < StillDegreesPerSecond ? _stillSeconds + deltaTime : 0f;
            StayBehind(turnedDegrees, settings);
            if (_steppingFoot == NoFoot)
                TryStartStep(settings);
            else
                MoveStep(settings, deltaTime);
        }

        // The walk or the flight moves the feet now.
        private void LetGo(float deltaTime) {
            float kept = Mathf.Exp(-deltaTime / LetGoSeconds);
            _degrees[Left] *= kept;
            _degrees[Right] *= kept;
            _steppingFoot = NoFoot;
            _turnSpeed = 0f;
            _stillSeconds = 0f;
        }

        private void StayBehind(float turnedDegrees, TurnStepSettings settings) {
            float max = settings.MaxBehindDegrees;
            for (int foot = 0; foot < _degrees.Length; foot++)
                _degrees[foot] = Mathf.Clamp(_degrees[foot] - turnedDegrees, -max, max);

            _stepFrom = Mathf.Clamp(_stepFrom - turnedDegrees, -max, max);
        }

        // The foot further behind goes; of two about alike (each rests a little off its place) the
        // one on the side the body turns to.
        private void TryStartStep(TurnStepSettings settings) {
            float left = Mathf.Abs(_degrees[Left]);
            float right = Mathf.Abs(_degrees[Right]);
            int foot = Mathf.Abs(left - right) <= settings.AlikeDegrees
                ? _degrees[Right] < 0f ? Right : Left
                : left > right ? Left : Right;

            float needed = _stillSeconds > settings.RestSeconds ? settings.RestDegrees : settings.StepDegrees;
            if (Mathf.Abs(_degrees[foot]) <= needed)
                return;

            _steppingFoot = foot;
            _stepFrom = _degrees[foot];
            _stepProgress = 0f;
            _stepHeight = Mathf.Min(Mathf.Abs(_stepFrom) / settings.StepDegrees, 1f);
        }

        private void MoveStep(TurnStepSettings settings, float deltaTime) {
            float speed = Mathf.Abs(_turnSpeed) / settings.FastTurnDegreesPerSecond;
            float seconds = Mathf.Lerp(settings.SlowStepSeconds, settings.FastStepSeconds, speed);
            _stepProgress = Mathf.Min(_stepProgress + deltaTime / seconds, 1f);

            float ahead = Mathf.Clamp(_turnSpeed * seconds, -settings.MaxAheadDegrees, settings.MaxAheadDegrees);
            _degrees[_steppingFoot] = Mathf.Lerp(_stepFrom, ahead, Mathf.SmoothStep(0f, 1f, _stepProgress));
            if (_stepProgress >= 1f)
                _steppingFoot = NoFoot;
        }
    }
}
