using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule.Yellow {
    // On the server, as the yellow plane passes the shop slowly: with somebody on it it speeds up once it is past, with nobody it is
    // gone soon and comes again later.
    public sealed class YellowPlaneBoarding : MonoBehaviour {
        [SerializeField] private YellowPlane _plane;

        private PlaneConfiguration _configuration;

        [Inject]
        private void InjectDependencies(PlaneConfiguration configuration) =>
            _configuration = configuration;

        private void Update() {
            if (NetworkServer.active == false || _plane.IsTakingAboard == false)
                return;

            YellowPlaneSettings settings = _configuration.Yellow;
            float past = _plane.MetersPastPlatform;
            if (past < settings.SpeedUpAfter)
                return;

            if (YellowPlaneCrew.IsAnybodyHooked(_plane))
                _plane.ServerSpeedUp();
            else if (past >= settings.MissedAfter)
                _plane.ServerVanish();
        }
    }
}
