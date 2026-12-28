using UnityEngine;

namespace Features.PlaneModule {
    // The physical body takes the plane over at full speed, but its interpolation begins from a standstill: for a physics
    // step or two the plane would hang in the air. Meanwhile what is seen of it goes straight on, and then eases back onto
    // the body.
    public sealed class PlaneTakeOffEase {
        private const float StraightSeconds = 0.06f;
        private const float EaseSeconds = 0.25f;

        private readonly Transform _root;
        private readonly Transform[] _parts;
        private readonly Vector3[] _homes;
        private readonly Vector3 _velocity;
        private Vector3 _from;
        private float _seconds = -1f;

        // How far ahead of the body the plane is seen.
        public Vector3 Offset { get; private set; }
        public bool IsOver { get; private set; }

        public PlaneTakeOffEase(Transform root, Transform[] parts, Vector3 velocity) {
            _root = root;
            _parts = parts;
            _from = root.position;
            _velocity = velocity;
            _homes = new Vector3[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                _homes[i] = parts[i].localPosition;
        }

        public void Shift(Vector3 delta) =>
            _from += delta;

        // Every frame from the one it takes off in.
        public void Step(float deltaTime) {
            _seconds = _seconds < 0f ? 0f : _seconds + deltaTime;
            Offset = _seconds <= StraightSeconds
                ? _from + _velocity * _seconds - _root.position
                : Offset * Mathf.Exp(-deltaTime / EaseSeconds);
            IsOver = _seconds > StraightSeconds && Offset.sqrMagnitude < 0.000001f;
            if (IsOver)
                Offset = Vector3.zero;

            Vector3 local = _root.InverseTransformVector(Offset);
            for (int i = 0; i < _parts.Length; i++)
                _parts[i].localPosition = _homes[i] + local;
        }
    }
}
