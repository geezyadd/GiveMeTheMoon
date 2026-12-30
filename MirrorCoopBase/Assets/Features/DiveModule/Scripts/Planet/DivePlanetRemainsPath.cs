using UnityEngine;

namespace Features.DiveModule.Planet {
    // One rock's way out of the planet to its place: fast at first, slower and slower. It starts wholly inside the
    // planet, a rock too big for that smaller than it is, and grows to its size on the way. The same on every peer.
    public readonly struct DivePlanetRemainsPath {
        // Of the planet's radius: how big a rock can start.
        private const float MAX_START_SIZE = 0.7f;

        private readonly Pose _rest;
        private readonly Vector3 _restScale;
        private readonly Vector3 _rockMiddle;
        private readonly Vector3 _inward;
        private readonly Vector3 _turnAxis;
        private readonly float _turnDegrees;
        private readonly float _startSize;

        public DivePlanetRemainsPath(Transform rock, Bounds rockBounds, Vector3 planetMiddle, float inwardShare,
            float startRadius, float turnDegrees) {
            _rest = new Pose(rock.position, rock.rotation);
            _restScale = rock.localScale;
            _rockMiddle = rockBounds.center;
            float rockRadius = rockBounds.extents.magnitude;
            _startSize = Mathf.Min(1f, MAX_START_SIZE * startRadius / rockRadius);
            Vector3 outward = _rockMiddle - planetMiddle;
            Vector3 start = Vector3.ClampMagnitude(outward * (1f - inwardShare), startRadius - rockRadius * _startSize);
            _inward = start - outward;
            // Across its way: it tumbles as it flies.
            _turnAxis = Vector3.Cross(_inward, Vector3.up).normalized;
            _turnDegrees = turnDegrees;
        }

        public Pose At(float progress, out Vector3 scale) {
            float left = (1f - progress) * (1f - progress) * (1f - progress);
            float size = Mathf.Lerp(1f, _startSize, left);
            Quaternion turn = Quaternion.AngleAxis(_turnDegrees * left, _turnAxis);
            Vector3 position = _rockMiddle + turn * (_rest.position - _rockMiddle) * size + _inward * left;
            scale = _restScale * size;
            return new Pose(position, turn * _rest.rotation);
        }
    }
}
