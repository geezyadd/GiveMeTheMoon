using System.Collections.Generic;
using Features.DiveModule.Cracking;
using UnityEngine;

namespace Features.DiveModule {
    // Draws an asteroid's cracks on this peer: each synced crack grows over the rock's surface from where it was hit as
    // damage goes into it. A crack's lines are laid out once, when it first shows, by walking the rock's collider;
    // the strips are one mesh on the child that carries this view.
    public sealed class DiveAsteroidCracks : MonoBehaviour {
        [Tooltip("The rock's collider: the cracks are laid over its surface.")]
        [SerializeField] private Collider _surface;
        [SerializeField] private MeshFilter _meshFilter;
        [Tooltip("The light shafts out of the cracks (DiveAsteroidShaftMesh), in this object's space.")]
        [SerializeField] private MeshFilter _shaftFilter;

        private readonly List<DiveAsteroidCrackPattern> _patterns = new();
        private readonly List<float> _growths = new();
        private readonly DiveAsteroidCrackMesh _builder = new();
        private readonly DiveAsteroidShaftMesh _shaftBuilder = new();
        private Mesh _mesh;
        private Mesh _shaftMesh;

        // True: a crack grew.
        public bool Show(IReadOnlyList<DiveAsteroidCrack> cracks, Transform space, float maxHealth, int seed,
                         DiveAsteroidFieldConfiguration configuration, DiveCrackSteps steps) {
            float size = space.lossyScale.x;
            float grownBefore = Sum(_growths);
            _growths.Clear();
            for (int i = 0; i < cracks.Count; i++) {
                if (i >= _patterns.Count)
                    _patterns.Add(Lay(space.TransformPoint(cracks[i].LocalPoint), seed * 31 + i, size, configuration));
                float damage = maxHealth * steps.OfRock(cracks[i].Damage / Mathf.Max(maxHealth, 0.0001f), space.localScale.x);
                _growths.Add(DiveAsteroidCrackRule.Growth(damage, maxHealth,
                    configuration.CrackFullDamageShare, configuration.CrackLeastGrowth));
            }
            while (_patterns.Count > cracks.Count)
                _patterns.RemoveAt(_patterns.Count - 1);

            if (_mesh == null) {
                _mesh = new Mesh { name = "AsteroidCracks" };
                _mesh.MarkDynamic();
                _meshFilter.sharedMesh = _mesh;
            }
            float scale = Mathf.Max(transform.lossyScale.x, 0.0001f);
            _builder.Build(_mesh, _patterns, _growths, configuration.CrackWidthPerMeter * size / scale,
                configuration.CrackLift / scale);
            BuildShafts(size / scale, configuration);
            return Sum(_growths) > grownBefore;
        }

        private static float Sum(List<float> growths) {
            float sum = 0f;
            foreach (float growth in growths)
                sum += growth;
            return sum;
        }

        private void BuildShafts(float size, DiveAsteroidFieldConfiguration configuration) {
            if (_shaftFilter == null)
                return;

            if (_shaftMesh == null) {
                _shaftMesh = new Mesh { name = "AsteroidLightShafts" };
                _shaftMesh.MarkDynamic();
                _shaftFilter.sharedMesh = _shaftMesh;
            }
            _shaftBuilder.Build(_shaftMesh, _patterns, _growths, configuration.ShaftSpacingShare * size,
                configuration.ShaftLengthShare * size, configuration.ShaftWidthShare * size,
                configuration.ShaftSinkShare * size, Time.timeSinceLevelLoad, configuration.ShaftFlySeconds);
        }

        private DiveAsteroidCrackPattern Lay(Vector3 hit, int seed, float size, DiveAsteroidFieldConfiguration configuration) {
            if (Project(hit, out Vector3 start, out Vector3 normal) == false)
                return null;

            // Laid out in this object's space, so the cracks stay on the rock as it moves and turns.
            Vector3 localStart = transform.InverseTransformPoint(start);
            Vector3 localNormal = transform.InverseTransformDirection(normal).normalized;
            float scale = Mathf.Max(transform.lossyScale.x, 0.0001f);
            return new DiveAsteroidCrackPattern(localStart, localNormal, seed,
                configuration.CrackArmShare * size / scale, configuration.CrackStepShare * size / scale, ProjectLocal);
        }

        private bool ProjectLocal(Vector3 near, out Vector3 point, out Vector3 normal) {
            bool found = Project(transform.TransformPoint(near), out Vector3 worldPoint, out Vector3 worldNormal);
            point = transform.InverseTransformPoint(worldPoint);
            normal = transform.InverseTransformDirection(worldNormal).normalized;
            return found;
        }

        // The surface point over a point near it, seen from outside the rock along the line through its middle.
        private bool Project(Vector3 near, out Vector3 point, out Vector3 normal) {
            Bounds bounds = _surface.bounds;
            float reach = bounds.extents.magnitude * 2f;
            Vector3 outward = near - bounds.center;
            if (outward.sqrMagnitude < 0.000001f)
                outward = Vector3.up;
            var ray = new Ray(bounds.center + outward.normalized * reach, -outward.normalized);
            if (_surface.Raycast(ray, out RaycastHit hit, reach * 2f)) {
                point = hit.point;
                normal = hit.normal;
                return true;
            }
            point = near;
            normal = outward.normalized;
            return false;
        }

        private void OnDestroy() {
            if (_mesh != null)
                Destroy(_mesh);
            if (_shaftMesh != null)
                Destroy(_shaftMesh);
        }
    }
}
