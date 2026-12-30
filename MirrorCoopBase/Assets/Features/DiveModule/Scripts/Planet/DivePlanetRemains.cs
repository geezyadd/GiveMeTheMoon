using System;
using UnityEngine;

namespace Features.DiveModule.Planet {
    // The huge rocks left where the planet was: out of sight until it blows up, then they fly apart out of it, each
    // wholly inside it at first, ever slower, and come to rest at their own places. Solid only at rest: a rope hooks a still rock as a fixed point.
    public sealed class DivePlanetRemains : MonoBehaviour {
        [SerializeField] private MeshCollider[] _rocks = Array.Empty<MeshCollider>();
        [Tooltip("How much nearer to the middle a rock starts, as a share of its distance.")]
        [SerializeField, Range(0f, 1f)] private float _inwardShare = 0.6f;
        [Tooltip("Every rock starts wholly inside a ball of this radius, so none shows up beside the planet: a little under the planet's own.")]
        [SerializeField, Min(1f)] private float _startRadius = 420f;
        [SerializeField, Min(0.1f)] private float _spreadSeconds = 14f;
        [Tooltip("How far a rock is turned when it starts.")]
        [SerializeField, Min(0f)] private float _startTurnDegrees = 25f;

        private readonly DiveSolidProbe _probe = new();
        private MeshRenderer[] _renderers;
        private DivePlanetRemainsPath[] _paths;
        private float _seconds;
        private bool _isShown;
        private bool _isAtRest;

        private void Awake() {
            _renderers = new MeshRenderer[_rocks.Length];
            _paths = new DivePlanetRemainsPath[_rocks.Length];
            for (int i = 0; i < _rocks.Length; i++) {
                _renderers[i] = _rocks[i].GetComponent<MeshRenderer>();
                _paths[i] = new DivePlanetRemainsPath(_rocks[i].transform, _renderers[i].bounds, transform.position,
                    _inwardShare, _startRadius, _startTurnDegrees);
            }

            Hide();
        }

        private void Update() {
            if (_isShown == false || _isAtRest)
                return;

            _seconds += Time.deltaTime;
            float progress = Mathf.Clamp01(_seconds / _spreadSeconds);
            MoveTo(progress);
            if (progress < 1f)
                return;

            _isAtRest = true;
            SetSolid(true);
        }

        public void FlyApart() {
            _seconds = 0f;
            _isAtRest = false;
            MoveTo(0f);
            SetShown(true);
        }

        // At their places at once, for a player who comes after the blast.
        public void ShowAtRest() {
            _seconds = _spreadSeconds;
            _isAtRest = true;
            MoveTo(1f);
            SetShown(true);
            SetSolid(true);
        }

        public void Hide() {
            SetSolid(false);
            SetShown(false);
        }

        // Runs the action with every rock solid at its final place, for IsClear, and puts them back as they were.
        public void RunAtRest(Action action) {
            MoveTo(1f);
            SetSolid(true);
            Physics.SyncTransforms();
            action();
            SetSolid(_isShown && _isAtRest);
            if (_isShown && _isAtRest == false)
                MoveTo(Mathf.Clamp01(_seconds / _spreadSeconds));
        }

        // No rock touches the ball or has it inside.
        public bool IsClear(Vector3 point, float radius) {
            foreach (MeshCollider rock in _rocks)
                if (_probe.Touches(rock, point, radius))
                    return false;

            return true;
        }

        private void MoveTo(float progress) {
            for (int i = 0; i < _rocks.Length; i++) {
                Pose pose = _paths[i].At(progress, out Vector3 scale);
                _rocks[i].transform.SetPositionAndRotation(pose.position, pose.rotation);
                _rocks[i].transform.localScale = scale;
            }
        }

        private void SetShown(bool isShown) {
            _isShown = isShown;
            foreach (MeshRenderer rockRenderer in _renderers)
                rockRenderer.enabled = isShown;
        }

        private void SetSolid(bool isSolid) {
            foreach (MeshCollider rock in _rocks)
                rock.enabled = isSolid;
        }
    }
}
