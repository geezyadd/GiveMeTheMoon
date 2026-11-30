using Features.CameraModule.Scripts.Services;
using Features.ConstellationModule.Data;
using Features.ConstellationModule.Scripts.Configurations;
using Features.ConstellationModule.Scripts.Definitions;
using UnityEngine;

namespace Features.ConstellationSearchModule.Scripts.Core {
    public sealed class ConstellationAimService : IConstellationAimService {
        private readonly IGameCameraService _gameCameraService;
        private readonly ConstellationCatalog _constellationCatalog;
        private readonly CelestialSkyFrameConfiguration _celestialSkyFrameConfiguration;
        private readonly ConstellationSkyYawModel _constellationSkyYawModel;

        public ConstellationAimService(IGameCameraService gameCameraService, ConstellationCatalog constellationCatalog,
                                       CelestialSkyFrameConfiguration celestialSkyFrameConfiguration, ConstellationSkyYawModel constellationSkyYawModel) {
            _gameCameraService = gameCameraService;
            _constellationCatalog = constellationCatalog;
            _celestialSkyFrameConfiguration = celestialSkyFrameConfiguration;
            _constellationSkyYawModel = constellationSkyYawModel;
        }

        public bool TryGetDirection(string constellationId, out Vector3 direction) {
            direction = default;
            if (_constellationCatalog.TryFindIndex(constellationId, out int index) == false)
                return false;

            Vector3 painted = _celestialSkyFrameConfiguration.CelestialToWorld * _constellationCatalog.Constellations[index].CelestialMiddle;
            direction = ConstellationAimRule.Turn(painted, _constellationSkyYawModel.YawDegrees);
            return true;
        }

        public bool TryGetViewAngle(string constellationId, out float degrees) {
            degrees = 0f;
            Camera camera = _gameCameraService.OutputCamera;
            if (camera == null || TryGetDirection(constellationId, out Vector3 direction) == false)
                return false;

            degrees = Vector3.Angle(camera.transform.forward, direction);
            return true;
        }
    }
}
