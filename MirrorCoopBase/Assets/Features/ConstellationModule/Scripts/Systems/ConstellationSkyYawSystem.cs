using Features.ConstellationModule.Data;
using UnityEngine;
using Zenject;

namespace Features.ConstellationModule.Scripts.Systems {
    // Turns the whole sky around the vertical axis by the yaw model, every frame on every peer: the highlighted
    // constellations through a global shader value (ConstellationAtInfinity turns every direction by it) and the
    // skybox through its _Rotation on a copy of the scene's skybox material (the asset is never changed). The built-in
    // skybox shaders turn by -angle compared with Quaternion.Euler, so the skybox gets the base rotation minus the yaw.
    public sealed class ConstellationSkyYawSystem : ILateTickable {
        private const string SKYBOX_ROTATION = "_Rotation";
        private const float FULL_TURN_DEGREES = 360f;
        private const float SAME_YAW_DEGREES = 0.0001f;

        private static readonly int SKY_YAW_PROPERTY = Shader.PropertyToID("_ConstellationSkyYaw");
        private static readonly int SKYBOX_ROTATION_PROPERTY = Shader.PropertyToID(SKYBOX_ROTATION);

        private readonly ConstellationSkyYawModel _constellationSkyYawModel;

        private Material _turnedSkybox;
        private float _baseRotation;
        private float _appliedYaw = float.NaN;

        public ConstellationSkyYawSystem(ConstellationSkyYawModel constellationSkyYawModel) =>
            _constellationSkyYawModel = constellationSkyYawModel;

        public void LateTick() {
            float yaw = _constellationSkyYawModel.YawDegrees;
            bool isSkyboxNew = RenderSettings.skybox != _turnedSkybox;
            if (isSkyboxNew == false && Mathf.Abs(Mathf.DeltaAngle(yaw, _appliedYaw)) < SAME_YAW_DEGREES)
                return;

            Shader.SetGlobalFloat(SKY_YAW_PROPERTY, yaw);
            if (isSkyboxNew)
                TakeSceneSkybox();

            if (_turnedSkybox != null)
                _turnedSkybox.SetFloat(SKYBOX_ROTATION_PROPERTY, Mathf.Repeat(_baseRotation - yaw, FULL_TURN_DEGREES));

            _appliedYaw = yaw;
        }

        // A scene load sets the scene's own skybox asset again: it gets a fresh copy to turn.
        private void TakeSceneSkybox() {
            Material sceneSkybox = RenderSettings.skybox;
            if (_turnedSkybox != null)
                Object.Destroy(_turnedSkybox);

            _turnedSkybox = null;
            if (sceneSkybox == null || sceneSkybox.HasProperty(SKYBOX_ROTATION_PROPERTY) == false)
                return;

            _baseRotation = sceneSkybox.GetFloat(SKYBOX_ROTATION_PROPERTY);
            _turnedSkybox = new Material(sceneSkybox) { name = sceneSkybox.name + " (turned)" };
            RenderSettings.skybox = _turnedSkybox;
        }
    }
}
