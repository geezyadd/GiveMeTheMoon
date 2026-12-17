using UnityEngine;

namespace Features.CameraModule.Scripts.SpeedLines {
    // The speed lines: thin streaks that fly past the local player around the view while the body moves fast.
    [CreateAssetMenu(menuName = "Game/Speed Lines Configuration", fileName = "SpeedLinesConfiguration")]
    public sealed class SpeedLinesConfiguration : ScriptableObject {
        [Tooltip("The particle system the streaks are emitted from (world space, stretched billboards).")]
        [SerializeField] private ParticleSystem _prefab;
        [Tooltip("The body's speed the lines start to show at, metres a second.")]
        [SerializeField, Min(0f)] private float _startSpeed = 10f;
        [Tooltip("The body's speed the lines are fullest at, metres a second.")]
        [SerializeField, Min(0.01f)] private float _fullSpeed = 30f;
        [Tooltip("How many streaks a second at the full speed.")]
        [SerializeField, Min(0f)] private float _linesPerSecond = 90f;
        [Tooltip("How opaque a streak is at the full speed, 0 to 1.")]
        [SerializeField, Range(0f, 1f)] private float _opacity = 0.35f;
        [Tooltip("How far ahead along the flight a streak is born, metres (from, to).")]
        [SerializeField] private Vector2 _aheadMeters = new(6f, 22f);
        [Tooltip("How far off the flight's line a streak is born, metres (from, to): the middle of the view stays clear.")]
        [SerializeField] private Vector2 _sideMeters = new(2.5f, 7f);
        [Tooltip("How fast a streak itself flies back past the player, as a share of the body's speed.")]
        [SerializeField, Min(0f)] private float _backSpeedShare = 0.6f;
        [Tooltip("How long a streak lives, seconds.")]
        [SerializeField, Min(0.01f)] private float _lifetime = 0.45f;
        [Tooltip("How thick a streak is, metres.")]
        [SerializeField, Min(0.001f)] private float _width = 0.025f;

        public ParticleSystem Prefab => _prefab;
        public float StartSpeed => _startSpeed;
        public float FullSpeed => _fullSpeed;
        public float LinesPerSecond => _linesPerSecond;
        public float Opacity => _opacity;
        public Vector2 AheadMeters => _aheadMeters;
        public Vector2 SideMeters => _sideMeters;
        public float BackSpeedShare => _backSpeedShare;
        public float Lifetime => _lifetime;
        public float Width => _width;
    }
}
