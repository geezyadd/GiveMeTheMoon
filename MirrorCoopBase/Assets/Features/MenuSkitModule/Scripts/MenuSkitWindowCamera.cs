using UnityEngine;

namespace Features.MenuSkitModule {
    // Makes the television's screen a real window into the studio: films the studio from where the player looks through the
    // glass, with the glass as the edges of the picture. A body that crosses the glass then meets its copy in front of it
    // without a seam: the studio's camera shows only what is behind the glass, the copy's shader only what is in front.
    // After the television has been moved for this frame.
    [DefaultExecutionOrder(1000)]
    [RequireComponent(typeof(Camera))]
    public sealed class MenuSkitWindowCamera : MonoBehaviour {
        private static readonly int GlassPlaneId = Shader.PropertyToID("_MenuSkitGlassPlane");

        [Tooltip("The middle of the television's glass, z out of the screen, scaled as the bodies that come out of it.")]
        [SerializeField] private Transform _glass;
        [Tooltip("The same place in the studio.")]
        [SerializeField] private Transform _studioGlass;
        [Tooltip("Half the glass's width and height, in the studio's metres.")]
        [SerializeField] private Vector2 _halfSize = new Vector2(1f, 0.75f);
        [Tooltip("The player's eye is never taken closer to the glass than this, in the studio's metres.")]
        [SerializeField, Min(0.01f)] private float _closest = 0.3f;

        private Camera _camera;
        private Camera _viewer;

        private void Awake() =>
            _camera = GetComponent<Camera>();

        private void OnDisable() =>
            _camera.ResetProjectionMatrix();

        private void LateUpdate() {
            if (_viewer == null)
                _viewer = Camera.main;
            if (_viewer == null)
                return;

            Vector3 eye = _glass.InverseTransformPoint(_viewer.transform.position);
            eye.z = Mathf.Max(eye.z, _closest);
            transform.SetPositionAndRotation(_studioGlass.TransformPoint(eye), _studioGlass.rotation * Quaternion.Euler(0f, 180f, 0f));
            _camera.projectionMatrix = Matrix4x4.Frustum(
                eye.x - _halfSize.x, eye.x + _halfSize.x, -_halfSize.y - eye.y, _halfSize.y - eye.y, eye.z, _camera.farClipPlane + eye.z);

            Vector3 outward = _glass.forward;
            Shader.SetGlobalVector(GlassPlaneId, new Vector4(outward.x, outward.y, outward.z, -Vector3.Dot(outward, _glass.position)));
        }
    }
}
