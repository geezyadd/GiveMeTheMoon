using UnityEngine;

namespace Features.MeteorModule.Scripts.View {
    // One trail look on a meteor: an instance of a trail prefab (a few trail renderers) under the meteor, with the
    // widths and lengths it came with, so it can be sized for each meteor again.
    public sealed class MeteorTrailLook {
        private readonly GameObject _root;
        private readonly TrailRenderer[] _renderers;
        private readonly float[] _widths;
        private readonly float[] _times;

        public MeteorTrailLook(GameObject root) {
            _root = root;
            _root.transform.localPosition = Vector3.zero;
            _root.transform.localRotation = Quaternion.identity;
            _renderers = root.GetComponentsInChildren<TrailRenderer>(true);
            _widths = new float[_renderers.Length];
            _times = new float[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++) {
                _widths[i] = _renderers[i].widthMultiplier;
                _times[i] = _renderers[i].time;
            }
        }

        public void Show(float widthScale, float timeScale) {
            for (int i = 0; i < _renderers.Length; i++) {
                _renderers[i].widthMultiplier = _widths[i] * widthScale;
                _renderers[i].time = _times[i] * timeScale;
            }

            _root.SetActive(true);
            Clear();
        }

        public void Hide() =>
            _root.SetActive(false);

        public void Clear() {
            foreach (TrailRenderer trail in _renderers)
                trail.Clear();
        }
    }
}
