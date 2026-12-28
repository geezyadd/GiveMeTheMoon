using System.Collections.Generic;
using UnityEngine;

namespace Features.DroneModule.Flight {
    // The places a search still has to look at, the cheapest first (a binary heap).
    public sealed class DroneSearchQueue {
        public readonly struct Entry {
            public readonly Vector3Int Place;
            public readonly Vector3Int From;
            // The way flown to the place, and with what is left to the target on top.
            public readonly float Flown;
            public readonly float Cost;

            public Entry(Vector3Int place, Vector3Int from, float flown, float cost) {
                Place = place;
                From = from;
                Flown = flown;
                Cost = cost;
            }
        }

        private readonly List<Entry> _heap = new();

        public int Count => _heap.Count;

        public void Clear() =>
            _heap.Clear();

        public void Add(in Entry entry) {
            _heap.Add(entry);
            int i = _heap.Count - 1;
            while (i > 0 && _heap[(i - 1) / 2].Cost > _heap[i].Cost) {
                Swap(i, (i - 1) / 2);
                i = (i - 1) / 2;
            }
        }

        public Entry TakeCheapest() {
            Entry cheapest = _heap[0];
            _heap[0] = _heap[^1];
            _heap.RemoveAt(_heap.Count - 1);
            int i = 0;
            while (true) {
                int child = i * 2 + 1;
                if (child >= _heap.Count)
                    return cheapest;

                if (child + 1 < _heap.Count && _heap[child + 1].Cost < _heap[child].Cost)
                    child++;
                if (_heap[i].Cost <= _heap[child].Cost)
                    return cheapest;

                Swap(i, child);
                i = child;
            }
        }

        private void Swap(int a, int b) =>
            (_heap[a], _heap[b]) = (_heap[b], _heap[a]);
    }
}
