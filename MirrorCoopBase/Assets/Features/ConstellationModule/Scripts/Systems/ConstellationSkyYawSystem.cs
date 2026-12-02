using Features.ConstellationModule.Data;
using UnityEngine;
using Zenject;

namespace Features.ConstellationModule.Scripts.Systems {
    // Turns the highlighted constellations around the vertical axis by the yaw model, every frame on every peer, through
    // a global shader value (ConstellationAtInfinity turns every direction by it). The scene's skybox is left as it is:
    // it is neither replaced nor turned.
    public sealed class ConstellationSkyYawSystem : ILateTickable {
        private const float SAME_YAW_DEGREES = 0.0001f;

        private static readonly int SKY_YAW_PROPERTY = Shader.PropertyToID("_ConstellationSkyYaw");

        private readonly ConstellationSkyYawModel _constellationSkyYawModel;

        private float _appliedYaw = float.NaN;

        public ConstellationSkyYawSystem(ConstellationSkyYawModel constellationSkyYawModel) =>
            _constellationSkyYawModel = constellationSkyYawModel;

        public void LateTick() {
            float yaw = _constellationSkyYawModel.YawDegrees;
            if (Mathf.Abs(Mathf.DeltaAngle(yaw, _appliedYaw)) < SAME_YAW_DEGREES)
                return;

            Shader.SetGlobalFloat(SKY_YAW_PROPERTY, yaw);
            _appliedYaw = yaw;
        }
    }
}
