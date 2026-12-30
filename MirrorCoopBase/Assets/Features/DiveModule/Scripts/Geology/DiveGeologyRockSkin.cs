using System;
using System.Collections.Generic;
using Features.DiveModule.Cracking;
using Features.DiveModule.Pooling;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Geology {
    // What a geology rock wears on this peer: its veins, its cracks and its glow go to GeologyRock.shader, GeologyFar.shader,
    // GeologyGem.shader and CrystalLightShaft.shader from here. A rock nothing hit yet wears materials shared by all that look the same (DiveRockMaterials
    // says why); only a hit one has values of its own.
    public sealed class DiveGeologyRockSkin : MonoBehaviour, IDiveRockPart {
        // As many as the shaders have room for.
        public const int MAX_VEINS = 5;
        public const int MAX_HITS = 6;

        private static readonly int[] VEINS = PropertiesOf("_Vein", MAX_VEINS);
        private static readonly int[] HITS = PropertiesOf("_Hit", MAX_HITS);
        private static readonly int STATE = Shader.PropertyToID("_State");
        private static readonly int GLOW = Shader.PropertyToID("_Glow");
        private static readonly int BRIGHTNESS = Shader.PropertyToID("_Brightness");
        private static readonly int VEIN_COLOR = Shader.PropertyToID("_VeinColor");

        [Tooltip("The stone in GeologyRock.shader, one renderer for each LOD that has it.")]
        [SerializeField] private Renderer[] _stones = Array.Empty<Renderer>();
        [Tooltip("The crystals in GeologyGem.shader, one renderer for each LOD that has them.")]
        [SerializeField] private Renderer[] _gems = Array.Empty<Renderer>();
        [Tooltip("The simple model for far away, in GeologyFar.shader.")]
        [SerializeField] private Renderer _far;
        [Tooltip("The light shafts out of the cracks and the veins, in CrystalLightShaft.shader (baked by Tools/Dive/Bake crystal " +
            "rock shafts). On in the prefab of a rock with veins, so the far rocks have them too.")]
        [SerializeField] private Renderer _shafts;

        private readonly Vector4[] _hits = new Vector4[MAX_HITS];

        private DiveRockMaterials _materials;
        private MaterialPropertyBlock _block;
        private Material _stoneMaterial;
        private Material _farMaterial;
        private Material _shaftMaterial;
        private Vector4[] _veins = Array.Empty<Vector4>();
        private bool _areVeinsUntouched = true;
        private float _lossPercent;
        private float _stoneGlow = 1f;
        private float _gemGlow = 1f;
        private float _shaftGlow;
        private float _shaftBrightness = 1f;
        private float _flash;
        private DiveCrackSteps _steps;
        private DiveAsteroidFieldConfiguration _configuration;

        [Inject]
        private void InjectDependencies(DiveRockMaterials materials, DiveCrackSteps steps,
            DiveAsteroidFieldConfiguration configuration) {
            _materials = materials;
            _steps = steps;
            _configuration = configuration;
        }

        public void ResetToNew() {
            Array.Clear(_hits, 0, _hits.Length);
            _veins = Array.Empty<Vector4>();
            _areVeinsUntouched = true;
            _lossPercent = 0f;
            _stoneGlow = 1f;
            _gemGlow = 1f;
            _shaftGlow = 0f;
            _shaftBrightness = 1f;
            _flash = 0f;
            Apply();
            ApplyShafts();
        }

        // A jump of the cracks: the light in them and its shafts flare up and fade.
        public void Flash() {
            if (_steps.IsOn == false)
                return;

            _flash = _configuration.CrackJumpFlash;
            enabled = true;
        }

        private void Update() {
            if (_flash <= 0f) {
                enabled = false;
                return;
            }

            _flash = Mathf.Max(0f, _flash - _configuration.CrackJumpFlash * Time.deltaTime / _configuration.CrackJumpFlashSeconds);
            Apply();
            ApplyShafts();
        }

        // Point in the rock's own space, w the strength: 1 untouched, 2 about to open, -1 burnt out.
        public void ShowVeins(Vector4[] veins, bool areUntouched) {
            _veins = veins;
            _areVeinsUntouched = areUntouched;
            Apply();
            ApplyShafts();
        }

        public void ShowHits(IReadOnlyList<DiveAsteroidCrack> cracks, float maxHealth) {
            // The shader takes the points in the mesh's own metres.
            float width = WidthOf(_stones[0].sharedMaterial);
            for (int i = 0; i < MAX_HITS; i++) {
                if (i >= cracks.Count) {
                    _hits[i] = Vector4.zero;
                    continue;
                }
                Vector3 point = cracks[i].LocalPoint * width;
                float open = 100f * _steps.OfRock(cracks[i].Damage / Mathf.Max(maxHealth, 0.0001f), transform.localScale.x);
                if (open > _hits[i].w)
                    Flash();
                _hits[i] = new Vector4(point.x, point.y, point.z, open);
            }
            Apply();
        }

        // Loss: the health lost, 0 to 1; the glows: times the materials' own.
        public void ShowDamage(float loss, float stoneGlow, float gemGlow) {
            _lossPercent = loss * 100f;
            _stoneGlow = stoneGlow;
            _gemGlow = gemGlow;
            Apply();
        }

        // Glow: how many shafts are out of the cracks, 0 to 1; the veins' ones shine whatever it is.
        public void ShowShafts(float glow, float brightness) {
            _shaftGlow = glow;
            _shaftBrightness = brightness;
            ApplyShafts();
        }

        public bool ShowsVeins(Renderer renderer) =>
            renderer == _far || renderer == _shafts || Array.IndexOf(_stones, renderer) >= 0;

        private void Apply() {
            Awaken();
            if (_lossPercent <= 0f && _areVeinsUntouched) {
                Wear(_stones, _materials.WithVeins(_stoneMaterial, VEINS, _veins), null);
                _far.sharedMaterial = _materials.WithVeins(_farMaterial, VEINS, _veins);
                _far.SetPropertyBlock(null);
            } else {
                _block.Clear();
                for (int i = 0; i < MAX_VEINS; i++)
                    _block.SetVector(VEINS[i], i < _veins.Length ? _veins[i] : Vector4.zero);
                _far.SetPropertyBlock(_block);
                _block.SetVector(VEIN_COLOR, _stoneMaterial.GetVector(VEIN_COLOR) * (1f + _flash));
                for (int i = 0; i < MAX_HITS; i++)
                    _block.SetVector(HITS[i], _hits[i]);
                Vector4 state = _stoneMaterial.GetVector(STATE);
                state.y = _lossPercent;
                _block.SetVector(STATE, state);
                _block.SetFloat(GLOW, _stoneMaterial.GetFloat(GLOW) * _stoneGlow * (1f + _flash));
                Wear(_stones, null, _block);
            }

            _block.Clear();
            if (_gemGlow > 1f)
                _block.SetFloat(GLOW, _gems[0].sharedMaterial.GetFloat(GLOW) * _gemGlow);
            Wear(_gems, null, _gemGlow > 1f ? _block : null);
        }

        private void ApplyShafts() {
            Awaken();
            _shafts.enabled = _shaftGlow > 0f || _veins.Length > 0;
            if (_shaftGlow <= 0f && _areVeinsUntouched) {
                _shafts.sharedMaterial = _materials.WithVeins(_shaftMaterial, VEINS, _veins);
                _shafts.SetPropertyBlock(null);
                return;
            }

            _block.Clear();
            for (int i = 0; i < MAX_VEINS; i++)
                _block.SetVector(VEINS[i], i < _veins.Length ? _veins[i] : Vector4.zero);
            _block.SetFloat(GLOW, _shaftGlow);
            _block.SetFloat(BRIGHTNESS, _shaftBrightness * (1f + _flash));
            _block.SetVector(VEIN_COLOR, _shaftMaterial.GetVector(VEIN_COLOR) * (1f + _flash));
            _shafts.SetPropertyBlock(_block);
        }

        private void Awaken() {
            if (_block != null)
                return;

            _block = new MaterialPropertyBlock();
            _stoneMaterial = _stones[0].sharedMaterial;
            _farMaterial = _far.sharedMaterial;
            _shaftMaterial = _shafts.sharedMaterial;
        }

        private static void Wear(Renderer[] renderers, Material material, MaterialPropertyBlock block) {
            foreach (Renderer worn in renderers) {
                if (material != null)
                    worn.sharedMaterial = material;
                worn.SetPropertyBlock(block);
            }
        }

        private static float WidthOf(Material stone) =>
            stone.GetVector(STATE).z;

        // What a renderer that shows veins wears on a rock with these untouched ones; asked of the prefab, for a rock with no object.
        public static Material UntouchedMaterialOf(Renderer renderer, Vector4[] veins, DiveRockMaterials materials) =>
            materials.WithVeins(renderer.sharedMaterial, VEINS, veins);

        private static int[] PropertiesOf(string name, int count) {
            var properties = new int[count];
            for (int i = 0; i < count; i++)
                properties[i] = Shader.PropertyToID(name + i);
            return properties;
        }
    }
}
