using System;
using UnityEngine;

namespace Features.PlaneModule {
    [Serializable]
    public sealed class PlaneViewLeanSettings {
        [Tooltip("How far the view leans while a barrel roll is held, degrees.")]
        [SerializeField, Range(0f, 45f)] private float _rollDegrees = 12f;
        [Tooltip("The share of the plane's bank in a turn that the view leans by.")]
        [SerializeField, Range(0f, 1f)] private float _bankShare = 0.22f;
        [Tooltip("The view never leans farther, degrees.")]
        [SerializeField, Range(0f, 45f)] private float _mostDegrees = 16f;
        [Tooltip("About how long it takes to lean over and back, seconds.")]
        [SerializeField, Min(0.01f)] private float _seconds = 0.25f;

        public float RollDegrees => _rollDegrees;
        public float BankShare => _bankShare;
        public float MostDegrees => _mostDegrees;
        public float Seconds => _seconds;
    }
}
