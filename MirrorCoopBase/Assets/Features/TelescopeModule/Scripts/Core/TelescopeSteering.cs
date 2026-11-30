using UnityEngine;

namespace Features.TelescopeModule.Core {
    // Who turns the telescope: the observer's mouse, or, once something is to be shown to everyone, a smooth turn to it
    // (the short way round) that then stays there until the observer gets the telescope back.
    public sealed class TelescopeSteering {
        private readonly TelescopeAim _aim;

        private Vector2 _from;
        private Vector2 _by;
        private float _seconds;
        private float _secondsDone;

        public bool IsGuided { get; private set; }

        public TelescopeSteering(TelescopeAim aim) =>
            _aim = aim;

        // Turns to this yaw (x) and pitch (y) over these seconds.
        public void Guide(Vector2 target, float seconds) {
            IsGuided = true;
            _from = new Vector2(_aim.Yaw, _aim.Pitch);
            _by = new Vector2(Mathf.DeltaAngle(_aim.Yaw, target.x), target.y - _aim.Pitch);
            _seconds = seconds;
            _secondsDone = 0f;
        }

        public void Release() =>
            IsGuided = false;

        public void Advance(Vector2 lookDegrees, float deltaTime) {
            if (IsGuided == false) {
                _aim.Turn(lookDegrees);
                return;
            }

            _secondsDone += deltaTime;
            float share = _seconds > 0f ? Mathf.SmoothStep(0f, 1f, _secondsDone / _seconds) : 1f;
            Vector2 aim = _from + _by * share;
            _aim.Set(aim.x, aim.y);
        }
    }
}
