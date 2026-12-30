using System.Collections.Generic;
using Features.DiveModule.Cracking;
using Features.DiveModule.Geology;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Veins {
    // Shows a rock's veins on this peer: hot cracks in its stone with light shafts out of them. They burn brighter as a vein
    // is drilled; an open one is burnt out.
    public sealed class DiveRockVeinLight : MonoBehaviour {
        private const float BURNT_OUT = -1f;

        [SerializeField] private DiveGeologyRockSkin _skin;

        private Vector4[] _shown = System.Array.Empty<Vector4>();
        private float[] _targets = System.Array.Empty<float>();
        private DiveRockVeinConfiguration _configuration;
        private DiveCrackSteps _steps;

        [Inject]
        private void InjectDependencies(DiveCrackSteps steps) =>
            _steps = steps;

        public void Place(IReadOnlyList<DiveRockVein> veins, DiveRockVeinConfiguration configuration) {
            _configuration = configuration;
            _shown = new Vector4[veins.Count];
            _targets = new float[veins.Count];
            for (int i = 0; i < veins.Count; i++) {
                _targets[i] = StrengthOf(i, veins[i]);
                _shown[i] = VeinAt(veins[i].LocalPoint, _targets[i]);
            }
            Apply();
        }

        public bool Draws(Renderer renderer) =>
            _skin.ShowsVeins(renderer);

        // What the renderer wears while nothing hit the veins, for a rock with no object.
        public static Material UntouchedMaterialOf(Renderer renderer, IReadOnlyList<Vector3> spots, DiveRockMaterials materials,
            DiveRockVeinConfiguration configuration) {
            var veins = new Vector4[spots.Count];
            for (int i = 0; i < veins.Length; i++)
                veins[i] = VeinAt(spots[i], configuration.Light.x);
            return DiveGeologyRockSkin.UntouchedMaterialOf(renderer, veins, materials);
        }

        public void Show(int index, in DiveRockVein vein) {
            if (index >= _shown.Length)
                return;

            float strength = StrengthOf(index, vein);
            if (strength > _targets[index])
                _skin.Flash();
            _targets[index] = strength;
            enabled = true;
        }

        private static Vector4 VeinAt(Vector3 point, float strength) =>
            new(point.x, point.y, point.z, strength);

        private float StrengthOf(int index, in DiveRockVein vein) =>
            vein.IsOpen
                ? BURNT_OUT
                : Mathf.Lerp(_configuration.Light.x, _configuration.Light.y,
                    _steps.OfVein(1f - vein.HealthShare, transform.localScale.x, index));

        private void Update() {
            bool isChanged = false;
            for (int i = 0; i < _shown.Length; i++) {
                if (Mathf.Approximately(_shown[i].w, _targets[i]))
                    continue;
                _shown[i].w = Mathf.MoveTowards(_shown[i].w, _targets[i], _configuration.LightSpeed * Time.deltaTime);
                isChanged = true;
            }
            if (isChanged)
                Apply();
            else
                enabled = false;
        }

        private void Apply() {
            bool areUntouched = true;
            foreach (Vector4 vein in _shown)
                areUntouched &= Mathf.Approximately(vein.w, _configuration.Light.x);
            _skin.ShowVeins(_shown, areUntouched);
        }
    }
}
