using UnityEngine;

namespace Features.PlaneModule {
    // How the pilot's view is held at the plane: level, whatever the plane does, or turning with it.
    public sealed class PlaneViewHold {
        private Quaternion _level = Quaternion.identity;
        private Quaternion _from;
        private Quaternion _onPlane;
        private float _seconds;
        private float _easeSeconds;
        private bool _turnsWithPlane;

        public void HoldLevel(float yaw) =>
            _level = Quaternion.Euler(0f, yaw, 0f);

        // From where it is now it eases to this turn on the plane.
        public void TurnWith(Quaternion plane, Quaternion onPlane, float seconds) {
            _from = Quaternion.Inverse(plane) * _level;
            _onPlane = onPlane;
            _easeSeconds = seconds;
            _seconds = 0f;
            _turnsWithPlane = true;
        }

        public Quaternion Step(Quaternion plane, float deltaTime) {
            if (_turnsWithPlane == false)
                return _level;

            _seconds += deltaTime;
            return plane * Quaternion.Slerp(_from, _onPlane, Mathf.SmoothStep(0f, 1f, _seconds / _easeSeconds));
        }
    }
}
