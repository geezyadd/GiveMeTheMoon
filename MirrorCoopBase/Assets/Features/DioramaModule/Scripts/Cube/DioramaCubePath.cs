using System;
using UnityEngine;

namespace Features.DioramaModule.Cube {
    // Where the raft and the cube are during a move, in the level's axes. The raft never tilts: over the cube in an arc
    // while the cube rolls under it, or round its corners to another side.
    [Serializable]
    public sealed class DioramaCubePath {
        [Tooltip("From the cube's middle to the raft's, metres.")]
        [SerializeField, Min(1f)] private float _raftDistance = 6.35f;
        [Tooltip("Of the raft's origin when it stands at a side.")]
        [SerializeField] private float _raftHeight = 4.2f;
        [Tooltip("How much higher the raft goes over a rolling cube: its corner and the rocks pass under.")]
        [SerializeField, Min(0f)] private float _rollRise = 7.5f;
        [SerializeField, Min(0f)] private float _slideRise = 1.5f;
        [Header("Seconds")]
        [SerializeField, Min(0.1f)] private float _rollSeconds = 4f;
        [SerializeField, Min(0.1f)] private float _slideSeconds = 1f;
        [Tooltip("The part of the way the cube rolls in: the raft is up before it and comes down after it.")]
        [SerializeField, Range(0f, 0.45f)] private float _rollMargin = 0.16f;

        public float GetSeconds(DioramaCubeState from, DioramaCubeState to) =>
            from.HasTurnOf(to) ? _slideSeconds : _rollSeconds;

        public Vector3 GetSpot(DioramaCubeSide side) =>
            side.Out() * _raftDistance + Vector3.up * _raftHeight;

        // Share: of the time, from 0 to 1.
        public Vector3 GetRaft(DioramaCubeState from, DioramaCubeState to, float share) {
            float way = Mathf.SmoothStep(0f, 1f, share);
            if (from.HasTurnOf(to))
                return GetSlide(from.Side, to.Side, way);

            float angle = way * Mathf.PI;
            return from.Side.Out() * (Mathf.Cos(angle) * _raftDistance)
                + Vector3.up * (_raftHeight + Mathf.Sin(angle) * _rollRise);
        }

        public Quaternion GetTurn(DioramaCubeState from, DioramaCubeState to, float share) {
            if (from.HasTurnOf(to))
                return to.Turn;

            float way = Mathf.InverseLerp(_rollMargin, 1f - _rollMargin, Mathf.SmoothStep(0f, 1f, share));
            return from.Side.Roll(90f * Mathf.SmoothStep(0f, 1f, way)) * from.Turn;
        }

        // Along the outline of a square round the cube.
        private Vector3 GetSlide(DioramaCubeSide from, DioramaCubeSide to, float way) {
            float start = GetAngle(from);
            float angle = (start + Mathf.DeltaAngle(start, GetAngle(to)) * way) * Mathf.Deg2Rad;
            var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            float longest = Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.z));
            float rise = Mathf.Sin(way * Mathf.PI) * _slideRise;
            return direction * (_raftDistance / longest) + Vector3.up * (_raftHeight + rise);
        }

        private static float GetAngle(DioramaCubeSide side) =>
            (int)side * 90f;
    }
}
