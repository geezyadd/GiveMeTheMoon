using UnityEngine;

namespace Features.TelescopeModule {
    // How a telescope turns, what is seen through it and when the server frees it.
    [CreateAssetMenu(fileName = nameof(TelescopeConfiguration) + "_Default", menuName = "Configurations/" + nameof(TelescopeConfiguration))]
    public sealed class TelescopeConfiguration : ScriptableObject {
        [Tooltip("The lowest the telescope looks, degrees above the horizon (below it: negative).")]
        [SerializeField, Range(-80f, 0f)] private float _minPitchDegrees = -40f;
        [Tooltip("The highest the telescope looks, degrees above the horizon.")]
        [SerializeField, Range(0f, 85f)] private float _maxPitchDegrees = 75f;
        [Tooltip("The layers seen through a telescope besides the skybox: the constellations, nothing of the world.")]
        [SerializeField] private LayerMask _visibleLayers;
        [Tooltip("How long the screen takes to go dark before the view changes to the telescope's or back, seconds.")]
        [SerializeField, Min(0.05f)] private float _coverSeconds = 0.25f;
        [Tooltip("How long the screen takes to clear again after the view has changed, seconds.")]
        [SerializeField, Min(0.05f)] private float _uncoverSeconds = 0.4f;
        [Tooltip("How long every used telescope takes to turn to a found constellation, seconds.")]
        [SerializeField, Min(0f)] private float _foundTurnSeconds = 1.2f;
        [Tooltip("The observer sends their aim at most once per this time, seconds.")]
        [SerializeField, Min(0.01f)] private float _aimSendIntervalSeconds = 0.05f;
        [Tooltip("How smoothly the others see the telescope turn, seconds (0: at once).")]
        [SerializeField, Min(0f)] private float _remoteAimSmoothingSeconds = 0.1f;
        [Tooltip("An observer further than this from the telescope (pushed away) loses it, meters.")]
        [SerializeField, Min(1f)] private float _leaveDistance = 4f;
        [Tooltip("A locked observer (a point's riddle) holds the interact button this long to give up and get up, seconds.")]
        [SerializeField, Min(0.1f)] private float _giveUpHoldSeconds = 2f;

        public float MinPitchDegrees => _minPitchDegrees;
        public float MaxPitchDegrees => _maxPitchDegrees;
        public LayerMask VisibleLayers => _visibleLayers;
        public float CoverSeconds => _coverSeconds;
        public float UncoverSeconds => _uncoverSeconds;
        public float FoundTurnSeconds => _foundTurnSeconds;
        public float AimSendIntervalSeconds => _aimSendIntervalSeconds;
        public float RemoteAimSmoothingSeconds => _remoteAimSmoothingSeconds;
        public float LeaveDistance => _leaveDistance;
        public float GiveUpHoldSeconds => _giveUpHoldSeconds;
    }
}
