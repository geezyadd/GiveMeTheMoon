using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Death {
    // The crystals of one drop on this peer: those that hang, and those someone has taken, which leave one after another.
    public sealed class DiveHangingDrop {
        private readonly struct Leaving {
            public readonly int Count;
            public readonly uint TakerNetId;
            public readonly float From;
            public readonly float Gap;

            public Leaving(int count, uint takerNetId, float from, float gap) {
                Count = count;
                TakerNetId = takerNetId;
                From = from;
                Gap = gap;
            }
        }

        private readonly List<DiveHangingCrystal> _crystals;
        private readonly Queue<Leaving> _leaving = new();
        private readonly float _bornTime;
        private int _left;
        private int _promised;

        public DiveHangingDrop(Vector3 point, float radius, float sightMeters, float bornTime,
            List<DiveHangingCrystal> crystals) {
            Point = point;
            Radius = radius;
            SightMeters = sightMeters;
            _bornTime = bornTime;
            _crystals = crystals;
        }

        public Vector3 Point { get; }
        // No crystal is ever farther from the point than this, metres.
        public float Radius { get; }
        public float SightMeters { get; }
        // Those on their way out still hang until their turn.
        public IReadOnlyList<DiveHangingCrystal> Crystals => _crystals;
        public bool IsEmpty => _crystals.Count == 0;

        public float AgeAt(float time) =>
            time - _bornTime;

        // So many crystals are the taker's now; they leave one by one within the time, seconds, with no longer gaps than this.
        // Returns how many of them will fly.
        public int Take(int count, uint takerNetId, float time, float gap, float within) {
            int leaving = Mathf.Min(count, _crystals.Count - _promised);
            if (leaving <= 0)
                return 0;

            _promised += leaving;
            _leaving.Enqueue(new Leaving(leaving, takerNetId, time, Mathf.Min(gap, within / leaving)));
            return leaving;
        }

        // The next crystal whose time to leave has come; false: none now.
        public bool TryLeave(float time, out DiveHangingCrystal crystal, out uint takerNetId) {
            crystal = default;
            takerNetId = 0;
            if (_leaving.TryPeek(out Leaving leaving) == false || time < leaving.From + leaving.Gap * _left)
                return false;

            takerNetId = leaving.TakerNetId;
            crystal = _crystals[^1];
            _crystals.RemoveAt(_crystals.Count - 1);
            _promised--;
            if (++_left < leaving.Count)
                return true;

            _left = 0;
            _leaving.Dequeue();
            return true;
        }
    }
}
