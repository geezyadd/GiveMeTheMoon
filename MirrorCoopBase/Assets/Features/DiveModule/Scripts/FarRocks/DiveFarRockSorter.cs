using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // Every frame finds the far rocks in view and groups them by look and LOD, on all the processor's cores: the main thread
    // only hands the work out and waits for it.
    public sealed class DiveFarRockSorter : IDisposable {
        private const int FIRST_CAPACITY = 1024;
        private const int ROCKS_PER_BATCH = 256;

        private NativeArray<float4> _rocks = new(FIRST_CAPACITY, Allocator.Persistent);
        private NativeArray<int> _looks = new(FIRST_CAPACITY, Allocator.Persistent);
        private NativeArray<Matrix4x4> _places = new(FIRST_CAPACITY, Allocator.Persistent);
        private NativeArray<int> _groups = new(FIRST_CAPACITY, Allocator.Persistent);
        private NativeArray<Matrix4x4> _gathered = new(FIRST_CAPACITY, Allocator.Persistent);
        private NativeArray<int2> _lookGroups = new(0, Allocator.Persistent);
        private NativeArray<float> _leastHeights = new(0, Allocator.Persistent);
        private NativeArray<int2> _ranges = new(0, Allocator.Persistent);
        private int _slotCount;

        // The places of the rocks to draw, group after group; good until the next Sort.
        public NativeArray<Matrix4x4> Gathered => _gathered;

        public void Dispose() {
            _rocks.Dispose();
            _looks.Dispose();
            _places.Dispose();
            _groups.Dispose();
            _gathered.Dispose();
            _lookGroups.Dispose();
            _leastHeights.Dispose();
            _ranges.Dispose();
        }

        // How high on the screen a rock of the look is at least for each of its LODs, the best first. Returns the look's index.
        public int AddLook(IReadOnlyList<float> leastHeights) {
            int look = _lookGroups.Length;
            int firstGroup = _leastHeights.Length;
            Resize(ref _lookGroups, look + 1);
            Resize(ref _leastHeights, firstGroup + leastHeights.Count);
            Resize(ref _ranges, firstGroup + leastHeights.Count);
            _lookGroups[look] = new int2(firstGroup, leastHeights.Count);
            for (int i = 0; i < leastHeights.Count; i++)
                _leastHeights[firstGroup + i] = leastHeights[i];

            return look;
        }

        public void Set(int slot, int look, in DiveFarRock rock) {
            if (slot >= _rocks.Length)
                Grow(Mathf.Max(slot + 1, _rocks.Length * 2));

            _slotCount = Mathf.Max(_slotCount, slot + 1);
            _rocks[slot] = new float4(rock.Position, rock.Size);
            _looks[slot] = look;
            _places[slot] = Matrix4x4.TRS(rock.Position, rock.Rotation, Vector3.one * rock.Size);
        }

        public void Remove(int slot) {
            if (slot < _slotCount)
                _rocks[slot] = float4.zero;
        }

        public void Clear() =>
            _slotCount = 0;

        public void Sort(in DiveFarRockView view) {
            JobHandle sorting = new DiveFarRockSortJob {
                Rocks = _rocks,
                Looks = _looks,
                LookGroups = _lookGroups,
                LeastHeights = _leastHeights,
                View = view,
                Groups = _groups
            }.Schedule(_slotCount, ROCKS_PER_BATCH);
            new DiveFarRockGatherJob {
                Count = _slotCount,
                Shown = view.Shown,
                Groups = _groups,
                Places = _places,
                Ranges = _ranges,
                Gathered = _gathered
            }.Schedule(sorting).Complete();
        }

        // Where the places of the look's LOD begin in Gathered and how many there are.
        public (int first, int count) RangeOf(int look, int lod) {
            int2 range = _ranges[_lookGroups[look].x + lod];
            return (range.x, range.y);
        }

        private void Grow(int capacity) {
            Resize(ref _rocks, capacity);
            Resize(ref _looks, capacity);
            Resize(ref _places, capacity);
            Resize(ref _groups, capacity);
            Resize(ref _gathered, capacity);
        }

        private static void Resize<T>(ref NativeArray<T> array, int length) where T : struct {
            var resized = new NativeArray<T>(length, Allocator.Persistent);
            NativeArray<T>.Copy(array, resized, Mathf.Min(array.Length, length));
            array.Dispose();
            array = resized;
        }
    }
}
