using UnityEngine;

namespace Features.DioramaModule.Level {
    // Joins a television's glass with the level it shows: a view right before the glass and the level's own view, which
    // show the same picture. The glass faces along its blue axis.
    public sealed class DioramaSeam : MonoBehaviour {
        [Tooltip("The quad the picture is on, scaled to its size in metres.")]
        [SerializeField] private Transform _glass;
        [Tooltip("Where the level is seen from.")]
        [SerializeField] private Transform _viewpoint;
        [SerializeField, Range(5f, 100f)] private float _levelFieldOfView = 20f;
        [SerializeField, Range(5f, 100f)] private float _screenFieldOfView = 60f;

        public float LevelFieldOfView => _levelFieldOfView;
        public float ScreenFieldOfView => _screenFieldOfView;
        public Pose LevelPose => new(_viewpoint.position, _viewpoint.rotation);
        public Vector2 GlassSize => _glass.lossyScale;
        public Vector3 GlassPosition => _glass.position;

        // The glass is flat, so before it the view may be as wide as it likes: the picture stays the same.
        public Pose GetScreenPose(float viewAspect) {
            float distance = DioramaSeamMath.ScreenDistance(GlassSize, viewAspect, _screenFieldOfView);
            Vector3 front = _glass.forward;
            return new Pose(_glass.position + front * distance, Quaternion.LookRotation(-front, _glass.up));
        }

        // What the camera that paints the glass must see for a view of that aspect to cut over without a jump.
        public float GetPaintFieldOfView(float viewAspect) =>
            DioramaSeamMath.PaintFieldOfView(GlassSize, viewAspect, _levelFieldOfView);
    }
}
