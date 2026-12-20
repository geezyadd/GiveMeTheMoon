using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Veins {
    // How one vein looks on this peer: a hot core in the stone with bright lines running out of it and a glow around it
    // that is seen from afar. It beats, ever faster, and swells as it is drilled; open, it is burnt out and dark.
    public sealed class DiveRockVeinMark : MonoBehaviour {
        private static readonly int BASE_COLOR = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer _core;
        [SerializeField] private Renderer _halo;
        [SerializeField] private MeshFilter _arms;
        [SerializeField] private Renderer _armsRenderer;

        private readonly List<DiveAsteroidCrackPattern> _patterns = new();
        private readonly List<float> _growths = new();
        private readonly DiveAsteroidCrackMesh _builder = new();

        private DiveRockVeinConfiguration _configuration;
        private MaterialPropertyBlock _block;
        private Mesh _mesh;
        private float _healthShare = 1f;
        private float _beat;
        private float _lift;

        public void Hide() =>
            gameObject.SetActive(false);

        // The mark's own space has no scale against the rock's, so the sizes below are shares of the rock.
        public void Place(in DiveRockVein vein, Collider surface, float rockSize, int seed,
            DiveRockVeinConfiguration configuration) {
            _configuration = configuration;
            _block ??= new MaterialPropertyBlock();
            gameObject.SetActive(true);
            transform.SetLocalPositionAndRotation(vein.LocalPoint, Quaternion.FromToRotation(Vector3.up, vein.LocalNormal));
            transform.localScale = Vector3.one;
            _beat = (seed & 63) / 63f;
            _patterns.Clear();
            for (int i = 0; i < configuration.ArmBunches; i++)
                _patterns.Add(new DiveAsteroidCrackPattern(Vector3.zero, Vector3.up, seed + i * 7919, configuration.ArmShare,
                    configuration.ArmStepShare, (Vector3 near, out Vector3 point, out Vector3 normal) =>
                        DiveRockSurface.ProjectIn(transform, surface, near, out point, out normal)));
            _mesh = new Mesh { name = "RockVein" };
            _arms.sharedMesh = _mesh;
            _arms.transform.localScale = Vector3.one;
            _halo.transform.localScale = Vector3.one * configuration.HaloShare;
            _lift = configuration.ArmLift / Mathf.Max(rockSize, 0.01f);
            Show(vein.HealthShare);
        }

        public void Show(float healthShare) {
            if (_configuration == null)
                return;

            _healthShare = healthShare;
            float drilled = 1f - healthShare;
            _growths.Clear();
            for (int i = 0; i < _patterns.Count; i++)
                _growths.Add(Mathf.Lerp(_configuration.LeastArms, 1f, drilled));
            _builder.Build(_mesh, _patterns, _growths, _configuration.ArmWidthShare, _lift);
            bool isOpen = healthShare <= 0f;
            _halo.enabled = isOpen == false;
            float width = _configuration.CoreRadiusShare * 2f * (isOpen ? 1f : Mathf.Lerp(1f, _configuration.SwollenScale, drilled));
            _core.transform.localScale = new Vector3(width, width * (isOpen ? 0.15f : 0.5f), width);
            if (isOpen) {
                Paint(_core, _configuration.OpenColor);
                Paint(_armsRenderer, _configuration.OpenColor);
            }
        }

        private void LateUpdate() {
            if (_configuration == null || _healthShare <= 0f)
                return;

            _beat += Time.deltaTime * Mathf.Lerp(_configuration.PulsesPerSecond.y, _configuration.PulsesPerSecond.x, _healthShare);
            float brightness = 1f - _configuration.PulseDepth * (0.5f + 0.5f * Mathf.Cos(_beat * 2f * Mathf.PI));
            Paint(_core, _configuration.CoreColor * brightness);
            Paint(_armsRenderer, _configuration.CoreColor * brightness);
            Paint(_halo, _configuration.HaloColor * brightness);
            TurnHaloToCamera();
        }

        // Pulled toward the camera, so the stone around the vein does not cut the glow.
        private void TurnHaloToCamera() {
            Camera view = Camera.main;
            if (view == null)
                return;

            Vector3 toCamera = (view.transform.position - transform.position).normalized;
            _halo.transform.SetPositionAndRotation(
                transform.position + toCamera * (_configuration.CoreRadiusShare * 2f * transform.lossyScale.x),
                Quaternion.LookRotation(-toCamera, view.transform.up));
        }

        // A vector: SetColor would convert the HDR colour again.
        private void Paint(Renderer target, Color color) {
            target.GetPropertyBlock(_block);
            _block.SetVector(BASE_COLOR, new Vector4(color.r, color.g, color.b, 1f));
            target.SetPropertyBlock(_block);
        }

        private void OnDestroy() {
            if (_mesh != null)
                Destroy(_mesh);
        }
    }
}
