using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.MenuSkitModule {
    // Films a television studio without the menu's daylight: while this camera draws, the scene's directional lights are
    // off and the ambient light is the studio's own, so only the studio's lamps are seen.
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public sealed class MenuSkitStudioCamera : MonoBehaviour {
        [SerializeField, ColorUsage(false, true)] private Color _ambient = new Color(0.05f, 0.04f, 0.1f);

        private readonly List<Light> _daylight = new List<Light>();

        private Light[] _sceneLights;
        private Camera _camera;
        private Color _sky;
        private Color _equator;
        private Color _ground;
        private bool _isDark;

        private void OnEnable() {
            _camera = GetComponent<Camera>();
            _sceneLights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            RenderPipelineManager.beginCameraRendering += Darken;
            RenderPipelineManager.endCameraRendering += Restore;
        }

        private void OnDisable() {
            RenderPipelineManager.beginCameraRendering -= Darken;
            RenderPipelineManager.endCameraRendering -= Restore;
            Restore();
        }

        private void Darken(ScriptableRenderContext context, Camera drawn) {
            if (drawn != _camera || _isDark)
                return;

            _isDark = true;
            _daylight.Clear();
            foreach (Light sceneLight in _sceneLights)
                AddDaylight(sceneLight);

            _sky = RenderSettings.ambientSkyColor;
            _equator = RenderSettings.ambientEquatorColor;
            _ground = RenderSettings.ambientGroundColor;
            SetAmbient(_ambient, _ambient, _ambient);
        }

        private void AddDaylight(Light sceneLight) {
            if (sceneLight == null || sceneLight.type != LightType.Directional || !sceneLight.enabled)
                return;

            sceneLight.enabled = false;
            _daylight.Add(sceneLight);
        }

        private void Restore(ScriptableRenderContext context, Camera drawn) {
            if (drawn == _camera)
                Restore();
        }

        private void Restore() {
            if (!_isDark)
                return;

            _isDark = false;
            foreach (Light sceneLight in _daylight)
                if (sceneLight != null)
                    sceneLight.enabled = true;
            SetAmbient(_sky, _equator, _ground);
        }

        private static void SetAmbient(Color sky, Color equator, Color ground) {
            RenderSettings.ambientSkyColor = sky;
            RenderSettings.ambientEquatorColor = equator;
            RenderSettings.ambientGroundColor = ground;
        }
    }
}
