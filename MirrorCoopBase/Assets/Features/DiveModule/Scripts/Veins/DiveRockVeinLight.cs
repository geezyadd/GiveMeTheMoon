using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Veins {
    // Shows a rock's veins on this peer with the rock's own light shafts: they stand only where a vein is, from the start,
    // and grow longer and brighter as it is drilled; an open vein's light goes out. CrystalLightShaft.shader takes the
    // veins as points with a strength.
    public sealed class DiveRockVeinLight : MonoBehaviour {
        // As many as CrystalLightShaft.shader has room for.
        public const int MAX_VEINS = 4;

        private static readonly int VEIN_COUNT = Shader.PropertyToID("_VeinCount");
        private static readonly int VEIN_REACH = Shader.PropertyToID("_VeinReach");
        private static readonly int VEINS = Shader.PropertyToID("_Veins");

        [Tooltip("The light shafts' renderer, the one the rock's glow uses.")]
        [SerializeField] private Renderer _shafts;

        private readonly Vector4[] _shown = new Vector4[MAX_VEINS];
        private readonly float[] _targets = new float[MAX_VEINS];

        private DiveRockVeinConfiguration _configuration;
        private MaterialPropertyBlock _block;
        private int _count;

        public void Place(IReadOnlyList<DiveRockVein> veins, DiveRockVeinConfiguration configuration) {
            _configuration = configuration;
            _block ??= new MaterialPropertyBlock();
            _count = Mathf.Min(veins.Count, MAX_VEINS);
            for (int i = 0; i < _count; i++) {
                _targets[i] = StrengthOf(veins[i]);
                Vector3 point = veins[i].LocalPoint;
                _shown[i] = new Vector4(point.x, point.y, point.z, _targets[i]);
            }
            Apply();
        }

        public bool IsShaft(Renderer renderer) =>
            renderer == _shafts;

        // The light of veins nothing hit yet, for a rock with no object.
        public static void SetUntouched(MaterialPropertyBlock block, IReadOnlyList<Vector3> spots,
            DiveRockVeinConfiguration configuration) {
            var veins = new Vector4[MAX_VEINS];
            int count = Mathf.Min(spots.Count, MAX_VEINS);
            for (int i = 0; i < count; i++)
                veins[i] = new Vector4(spots[i].x, spots[i].y, spots[i].z, configuration.Light.x);
            block.SetFloat(VEIN_COUNT, count);
            block.SetFloat(VEIN_REACH, configuration.LightReachShare);
            block.SetVectorArray(VEINS, veins);
        }

        public void Show(int index, in DiveRockVein vein) {
            if (index >= _count)
                return;

            _targets[index] = StrengthOf(vein);
            enabled = true;
        }

        private float StrengthOf(in DiveRockVein vein) =>
            vein.IsOpen ? 0f : Mathf.Lerp(_configuration.Light.y, _configuration.Light.x, vein.HealthShare);

        private void Update() {
            bool isChanged = false;
            for (int i = 0; i < _count; i++) {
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
            if (_count == 0)
                return;

            _shafts.enabled = true;
            _shafts.GetPropertyBlock(_block);
            _block.SetFloat(VEIN_COUNT, _count);
            _block.SetFloat(VEIN_REACH, _configuration.LightReachShare);
            _block.SetVectorArray(VEINS, _shown);
            _shafts.SetPropertyBlock(_block);
        }
    }
}
