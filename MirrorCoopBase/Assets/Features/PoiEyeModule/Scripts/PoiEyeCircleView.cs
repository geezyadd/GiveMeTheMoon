using System.Collections.Generic;
using Features.PoiEyeModule.Core;
using Features.PoiPathModule.Core;
using UnityEngine;
using Zenject;

namespace Features.PoiEyeModule {
    // Every peer: red's circles on the bridge's floor, one ring of the prefab's own per circle (spare ones hidden). The
    // rings are children of the point, so a world shift moves them along.
    public sealed class PoiEyeCircleView : MonoBehaviour {
        private const int SEGMENTS = 48;

        [SerializeField] private PoiEye _poiEye;
        [Tooltip("The rings, one per possible circle; local-space loops.")]
        [SerializeField] private LineRenderer[] _rings = new LineRenderer[0];
        [Tooltip("How high over the floor the rings are drawn, m.")]
        [SerializeField, Min(0f)] private float _height = 0.06f;

        private PoiEyeConfiguration _poiEyeConfiguration;

        [Inject]
        private void InjectDependencies(PoiEyeConfiguration poiEyeConfiguration) =>
            _poiEyeConfiguration = poiEyeConfiguration;

        private void Start() {
            Vector3[] points = new Vector3[SEGMENTS];
            float radius = _poiEyeConfiguration.CircleRadius;
            for (int i = 0; i < SEGMENTS; i++) {
                float angle = i * Mathf.PI * 2f / SEGMENTS;
                points[i] = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            }

            foreach (LineRenderer ring in _rings) {
                ring.positionCount = SEGMENTS;
                ring.SetPositions(points);
            }
        }

        private void LateUpdate() {
            IReadOnlyList<PoiEyeCircle> circles = _poiEye.Circles;
            PoiPathFrame frame = _poiEye.Path.Frame;
            Quaternion floor = _poiEye.Path.transform.rotation;
            for (int i = 0; i < _rings.Length; i++) {
                bool isShown = i < circles.Count;
                _rings[i].gameObject.SetActive(isShown);
                if (isShown)
                    _rings[i].transform.SetPositionAndRotation(frame.ToWorld(new Vector3(circles[i].Center.x, _height, circles[i].Center.y)), floor);
            }
        }
    }
}
