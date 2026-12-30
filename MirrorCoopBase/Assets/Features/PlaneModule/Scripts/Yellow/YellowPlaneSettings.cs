using System;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // How the yellow plane flies past the shop's platform.
    [Serializable]
    public sealed class YellowPlaneSettings {
        [Tooltip("Metres a second.")]
        [SerializeField, Min(1f)] private float _speed = 50f;
        [Tooltip("How near its middle comes to the middle of the platform, metres.")]
        [SerializeField, Min(0f)] private float _passDistance = 75f;
        [Tooltip("At least so much higher than the platform, metres.")]
        [SerializeField] private float _passHeight = 15f;
        [Tooltip("The side of the platform it passes on, degrees from the world's forward: 180 is before the shop, where the players stand.")]
        [SerializeField] private float _passSide = 180f;
        [Tooltip("It may pass this far to either side of that, degrees.")]
        [SerializeField, Range(0f, 180f)] private float _passSideSpread = 65f;
        [Tooltip("It appears so far before the platform and is gone so far past it, metres.")]
        [SerializeField, Min(40f)] private float _reach = 260f;
        [Tooltip("It takes a way with nothing nearer than this to its middle, metres: its wings are 11.5 m long.")]
        [SerializeField, Min(0f)] private float _leastRoom = 12.5f;
        [Tooltip("It rocks from wing to wing this far, degrees.")]
        [SerializeField, Range(0f, 45f)] private float _swayDegrees = 3f;
        [SerializeField, Min(0.1f)] private float _swaySeconds = 3.5f;

        [Header("The island")]
        [Tooltip("Once its note is taken the island is marked for a player farther from its middle than this, metres.")]
        [SerializeField, Min(0f)] private float _islandMarkBeyond = 60f;

        public float Speed => _speed;
        public float PassDistance => _passDistance;
        public float PassHeight => _passHeight;
        public float PassSide => _passSide;
        public float PassSideSpread => _passSideSpread;
        public float Reach => _reach;
        public float LeastRoom => _leastRoom;
        public float SwayDegrees => _swayDegrees;
        public float SwaySeconds => _swaySeconds;
        public float IslandMarkBeyond => _islandMarkBeyond;
    }
}
