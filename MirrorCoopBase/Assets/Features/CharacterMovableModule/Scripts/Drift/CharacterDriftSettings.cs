using System;
using UnityEngine;

namespace Features.CharacterMovableModule.Scripts.Drift {
    // How a player drifts in open space: the exit velocity fades to a slow drift, the move keys give a weak push
    // along the view, and the body turns to fly head first.
    [Serializable]
    public sealed class CharacterDriftSettings {
        [Tooltip("How fast the speed above the slow drift fades, per second (exponential).")]
        [SerializeField, Min(0f)] private float _dampingPerSecond = 1.2f;
        [Tooltip("The slow drift the exit velocity fades to, meters per second; a slower drift keeps its speed.")]
        [SerializeField, Min(0f)] private float _driftSpeedMetersPerSecond = 0.6f;
        [Tooltip("The move keys push a player adrift. Off: only the rope and the backpack move them (an AI body still steers itself).")]
        [SerializeField] private bool _moveKeysPush = true;
        [Tooltip("The move keys' push, meters per second squared: a way to nudge, not to fly.")]
        [SerializeField, Min(0f)] private float _pushAcceleration = 3f;
        [Tooltip("The move keys never push faster than this, meters per second.")]
        [SerializeField, Min(0f)] private float _maxPushSpeedMetersPerSecond = 4f;
        [Tooltip("The body turns to the move keys as if they pushed it this many times harder, though it flies as slowly as the push above makes it. 0: it turns only by its real flight.")]
        [SerializeField, Min(0f)] private float _moveKeysTurnScale = 15f;
        [Tooltip("How fast the push turns toward the direction the move keys ask for, per second: 4 takes a quarter of a second from none to full and half a second from one side to the other. 0: at once.")]
        [SerializeField, Min(0f)] private float _pushTurnPerSecond = 4f;
        [Tooltip("How fast the body turns to fly head first along its flight, per second (exponential; 2 is about a second and a half).")]
        [SerializeField, Min(0f)] private float _headFirstTurnPerSecond = 2f;
        [Tooltip("Slower than this, meters per second, the body stands upright instead of following the flight.")]
        [SerializeField, Min(0f)] private float _headFirstMinSpeedMetersPerSecond = 0.3f;
        [Tooltip("From this speed on, meters per second, the body flies fully head first; between the minimum and this it leans a share of the way.")]
        [SerializeField, Min(0f)] private float _headFirstFullSpeedMetersPerSecond = 6f;

        public float DampingPerSecond => _dampingPerSecond;
        public float HeadFirstTurnPerSecond => _headFirstTurnPerSecond;
        public float HeadFirstMinSpeedMetersPerSecond => _headFirstMinSpeedMetersPerSecond;
        public float HeadFirstFullSpeedMetersPerSecond => _headFirstFullSpeedMetersPerSecond;
        public float DriftSpeedMetersPerSecond => _driftSpeedMetersPerSecond;
        public bool MoveKeysPush => _moveKeysPush;
        public float PushAcceleration => _pushAcceleration;
        public float MaxPushSpeedMetersPerSecond => _maxPushSpeedMetersPerSecond;
        public float MoveKeysTurnScale => _moveKeysTurnScale;
        public float PushTurnPerSecond => _pushTurnPerSecond;

        public CharacterDriftSettings() {
        }

        public CharacterDriftSettings(float dampingPerSecond, float driftSpeedMetersPerSecond, float pushAcceleration, float maxPushSpeedMetersPerSecond) {
            _dampingPerSecond = dampingPerSecond;
            _driftSpeedMetersPerSecond = driftSpeedMetersPerSecond;
            _pushAcceleration = pushAcceleration;
            _maxPushSpeedMetersPerSecond = maxPushSpeedMetersPerSecond;
        }
    }
}
