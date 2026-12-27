using System;
using UnityEngine;

namespace Features.PlaneModule {
    // One moving surface of the plane: an aileron, an elevator or the rudder.
    [Serializable]
    public sealed class PlaneFlap {
        [Tooltip("Turns around its own X, the hinge.")]
        [SerializeField] private Transform _pivot;
        [Tooltip("How much it answers to the pitch, the yaw and the roll, -1 to 1.")]
        [SerializeField] private Vector3 _answer;

        private Quaternion _home;
        private bool _hasHome;

        // The turn is the plane's, each axis as a share of a full one.
        public void Show(Vector3 turn, float mostDegrees) {
            // It left with a torn off wing, which is gone by now.
            if (_pivot == null)
                return;

            if (_hasHome == false) {
                _home = _pivot.localRotation;
                _hasHome = true;
            }

            _pivot.localRotation = _home * Quaternion.Euler(Degrees(turn, _answer, mostDegrees), 0f, 0f);
        }

        public static float Degrees(Vector3 turn, Vector3 answer, float mostDegrees) =>
            Mathf.Clamp(Vector3.Dot(turn, answer), -1f, 1f) * mostDegrees;
    }
}
