using System;
using UnityEngine;

namespace Features.PlaneModule {
    [Serializable]
    public sealed class PlaneFlightSettings {
        [Tooltip("The plane always flies forward at this speed, metres a second.")]
        [SerializeField, Min(0f)] private float _speed = 40f;
        [Tooltip("How fast it gets its speed and course back after a hit, metres a second squared.")]
        [SerializeField, Min(0f)] private float _acceleration = 60f;
        [Tooltip("The fastest turn toward where the pilot looks, degrees a second.")]
        [SerializeField, Min(0f)] private float _turnDegreesPerSecond = 75f;
        [Tooltip("How fast a turn builds up, degrees a second squared.")]
        [SerializeField, Min(0f)] private float _turnAcceleration = 160f;
        [Tooltip("How fast the turn goes over to another side, degrees a second per second: less is heavier.")]
        [SerializeField, Min(1f)] private float _turnChangePerSecond = 600f;
        [Tooltip("The turn slows down near its end: at most this many times the angle left, per second.")]
        [SerializeField, Min(0.1f)] private float _turnEasePerSecond = 2.5f;
        [Tooltip("How far it leans per degree left to turn sideways.")]
        [SerializeField, Min(0f)] private float _bankPerDegree = 1.2f;
        [SerializeField, Range(0f, 89f)] private float _maxBankDegrees = 55f;
        [Tooltip("How fast it leans over and back, per second.")]
        [SerializeField, Min(0.1f)] private float _bankPerSecond = 4f;

        [Tooltip("How fast its up goes after the view's up, shares a second.")]
        [SerializeField, Min(0f)] private float _levelPerSecond = 8f;
        [Header("Boost")]
        [Tooltip("Its speed while the boost is held, metres a second.")]
        [SerializeField, Min(0f)] private float _boostSpeed = 60f;
        [Tooltip("How long it takes to get to the boost's speed, seconds.")]
        [SerializeField, Min(0.01f)] private float _boostUpSeconds = 0.7f;
        [Tooltip("And back to the usual one once let go, seconds.")]
        [SerializeField, Min(0.01f)] private float _boostDownSeconds = 1.1f;
        [Tooltip("The share of its turn speed it keeps in a boost.")]
        [SerializeField, Range(0.1f, 1f)] private float _boostTurnShare = 0.8f;
        [Header("Barrel roll")]
        [Tooltip("How fast it spins while a side is held, degrees a second.")]
        [SerializeField, Min(0f)] private float _rollDegreesPerSecond = 400f;
        [Tooltip("How the spin builds up while a side is held: the share of the full speed over the share of the time below.")]
        [SerializeField] private AnimationCurve _rollSpeedUp = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [Tooltip("How long it takes to reach the full speed, seconds.")]
        [SerializeField, Min(0.01f)] private float _rollSpeedUpSeconds = 0.9f;
        [Tooltip("Let go at this share of the full speed or faster, it finishes the round; slower, it takes the nearest way back.")]
        [SerializeField, Range(0f, 1f)] private float _rollFinishFromShare = 0.4f;
        [Tooltip("How hard it is pulled back upright once let go.")]
        [SerializeField, Min(0.1f)] private float _rollReturnStiffness = 6f;

        public float Speed => _speed;
        public float BoostSpeed => _boostSpeed;
        public float BoostUpSeconds => _boostUpSeconds;
        public float BoostDownSeconds => _boostDownSeconds;
        public float BoostTurnShare => _boostTurnShare;
        public float Acceleration => _acceleration;
        public float TurnDegreesPerSecond => _turnDegreesPerSecond;
        public float TurnAcceleration => _turnAcceleration;
        public float TurnChangePerSecond => _turnChangePerSecond;
        public float TurnEasePerSecond => _turnEasePerSecond;
        public float BankPerDegree => _bankPerDegree;
        public float MaxBankDegrees => _maxBankDegrees;
        public float BankPerSecond => _bankPerSecond;
        public float LevelPerSecond => _levelPerSecond;
        public float RollDegreesPerSecond => _rollDegreesPerSecond;
        public AnimationCurve RollSpeedUp => _rollSpeedUp;
        public float RollSpeedUpSeconds => _rollSpeedUpSeconds;
        public float RollFinishFromShare => _rollFinishFromShare;
        public float RollReturnStiffness => _rollReturnStiffness;

        // How much of a boost this speed is, 0 to 1.
        public float BoostShareAt(float speed) =>
            Mathf.InverseLerp(_speed, _boostSpeed, speed);
    }
}
