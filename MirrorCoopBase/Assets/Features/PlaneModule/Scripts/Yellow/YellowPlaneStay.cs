using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // On the server: sends the circling yellow plane from the island to the shop once the players there are ready
    // (YellowPlaneStayRule), and calls it back for whoever is left on the island.
    public sealed class YellowPlaneStay : MonoBehaviour {
        [SerializeField] private YellowPlane _plane;
        [Tooltip("The plane waits until somebody has taken the cartridge from the island.")]
        [SerializeField] private YellowPlaneCalls _calls;

        private PlaneConfiguration _configuration;
        private float _waitedSeconds;
        private float? _secondsToWait;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration) =>
            _configuration = configuration;

        private void Update() {
            if (NetworkServer.active == false)
                return;

            // Before the island is there nobody is waited for or fetched at its place.
            if (_calls.IsIslandThere == false)
                return;

            YellowPlaneSettings settings = _configuration.Yellow;
            int near = YellowPlaneCrew.CountNear(_plane.IslandPosition, settings.CrewDistance);
            int aboard = YellowPlaneCrew.CountAboard(_plane, _plane.IslandPosition, settings.CrewDistance);
            float? secondsToWait = null;
            if (_plane.IsCircling)
                secondsToWait = YellowPlaneStayRule.SecondsToLeave(near, aboard, _calls.IsCartridgeOnIsland, settings);
            else if (_plane.IsFlying == false && near > 0)
                secondsToWait = settings.ComeBackSeconds;

            // Something has changed: the wait starts over.
            if (secondsToWait != _secondsToWait)
                _waitedSeconds = 0f;
            _secondsToWait = secondsToWait;
            if (secondsToWait == null)
                return;

            _waitedSeconds += Time.deltaTime;
            if (_waitedSeconds < secondsToWait)
                return;

            _secondsToWait = null;
            if (_plane.IsCircling)
                _plane.ServerLeaveIsland();
            else
                _plane.ServerFlyToIsland();
        }
    }
}
