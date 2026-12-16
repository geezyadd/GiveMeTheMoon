using Features.CameraModule.Scripts.Services;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrappleModule {
    // The local player's view while the feet are planted on a rock (Plant Orbits View): a third-person orbit around the
    // rock's middle (IGameCameraService.BeginOrbitView), turned only by the mouse. The middle is the geometric one, the
    // centre of the rock's meshes' bounds in the rock's own frame (not the centre of mass). Its anchor follows it
    // but never turns, so the rock's own spin does not move the view. It starts over the player, looking at the middle,
    // and blends in and back to the player's own view over Plant Orbit Blend Seconds.
    public sealed class GrapplePlantOrbitView : MonoBehaviour {
        private const string ANCHOR_NAME = "RockOrbitAnchor";

        [SerializeField] private PlayerGrapple _grapple;

        private IGameCameraService _cameras;
        private GrappleConfiguration _configuration;
        private Transform _anchor;
        private Rigidbody _rock;
        private Vector3 _rockLocalMiddle;
        private bool _isOrbiting;

        [Inject]
        private void InjectDependencies(IGameCameraService cameras, GrappleConfiguration configuration) {
            _cameras = cameras;
            _configuration = configuration;
        }

        private void OnDisable() =>
            StopOrbit(0f);

        private void OnDestroy() {
            if (_anchor != null)
                Destroy(_anchor.gameObject);
        }

        private void Update() {
            if (_configuration == null || _cameras == null || _grapple.isOwned == false)
                return;

            Rigidbody rock = PlantedRock(out Vector3 plantPoint);
            if (rock == null) {
                StopOrbit(_configuration.PlantOrbitBlendSeconds);
                return;
            }

            if (_isOrbiting && rock != _rock)
                StopOrbit(0f);

            if (_rock != rock)
                _rockLocalMiddle = LocalMeshMiddle(rock.transform);

            _rock = rock;
            EnsureAnchor();
            _anchor.SetPositionAndRotation(rock.transform.TransformPoint(_rockLocalMiddle), Quaternion.identity);
            if (_isOrbiting)
                return;

            Vector3 fromMiddle = plantPoint - _anchor.position;
            float distance = fromMiddle.magnitude + _configuration.PlantOrbitDistance;
            _cameras.BeginOrbitView(_anchor, distance, -fromMiddle, _configuration.PlantOrbitBlendSeconds);
            _isOrbiting = true;
        }

        private Rigidbody PlantedRock(out Vector3 plantPoint) {
            plantPoint = Vector3.zero;
            if (_configuration.PlantOrbitsView == false || _grapple.TryGetPlant(out plantPoint, out _) == false)
                return null;

            if (_grapple.TryGetAnchorPoint(out _, out NetworkIdentity target) == false || target == null)
                return null;

            return target.GetComponent<Rigidbody>();
        }

        // The centre of every mesh's bounds under the rock, in the rock's own frame, so it turns with the rock and stays in
        // the rock's middle; read from the drawn (interpolated) transform each frame, so the view does not step with the
        // physics. With no mesh, the rock's origin.
        private static Vector3 LocalMeshMiddle(Transform rock) {
            bool hasBounds = false;
            Bounds bounds = default;
            foreach (MeshFilter filter in rock.GetComponentsInChildren<MeshFilter>()) {
                if (filter.sharedMesh == null)
                    continue;

                Bounds meshBounds = filter.sharedMesh.bounds;
                Vector3 extents = meshBounds.extents;
                for (int corner = 0; corner < 8; corner++) {
                    Vector3 offset = new(
                        (corner & 1) == 0 ? -extents.x : extents.x,
                        (corner & 2) == 0 ? -extents.y : extents.y,
                        (corner & 4) == 0 ? -extents.z : extents.z);
                    Vector3 point = rock.InverseTransformPoint(filter.transform.TransformPoint(meshBounds.center + offset));
                    if (hasBounds) {
                        bounds.Encapsulate(point);
                    } else {
                        bounds = new Bounds(point, Vector3.zero);
                        hasBounds = true;
                    }
                }
            }

            return hasBounds ? bounds.center : Vector3.zero;
        }

        private void EnsureAnchor() {
            if (_anchor == null)
                _anchor = new GameObject(ANCHOR_NAME).transform;
        }

        private void StopOrbit(float blendSeconds) {
            if (_isOrbiting == false)
                return;

            _isOrbiting = false;
            _rock = null;
            _cameras?.EndOrbitView(blendSeconds);
        }
    }
}
