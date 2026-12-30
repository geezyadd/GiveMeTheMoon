using System.Collections.Generic;
using System.Linq;
using Features.DiveModule.FarRocks;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveFarRockSorterTests {
        private const int ROCKS = 5000;
        private const float MARGIN = 0.15f;
        private static readonly float[][] HEIGHTS = { new[] { 0.2f, 0.05f, 0.004f }, new[] { 0.01f }, new[] { 0.1f, 0.002f } };

        private GameObject _eye;
        private Camera _camera;
        private Plane[] _planes;

        [SetUp]
        public void SetUp() {
            Random.InitState(7);
            _eye = new GameObject("Eye");
            _eye.transform.SetPositionAndRotation(new Vector3(20f, 5f, -30f), Quaternion.Euler(10f, 40f, 0f));
            _camera = _eye.AddComponent<Camera>();
            _camera.farClipPlane = 1200f;
            _planes = GeometryUtility.CalculateFrustumPlanes(_camera);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_eye);

        // Each rock looked at one by one, the plain way, must give the same groups in the same order.
        [TestCase(1f)]
        [TestCase(0.4f, Description = "still growing in")]
        public void Sort_FindsTheSameRocksAsLookingAtThemOneByOne(float shown) {
            using var sorter = new DiveFarRockSorter();
            foreach (float[] heights in HEIGHTS)
                sorter.AddLook(heights);

            var expected = new Dictionary<(int look, int lod), List<Matrix4x4>>();
            for (int slot = 0; slot < ROCKS; slot++) {
                int look = slot % HEIGHTS.Length;
                var rock = new DiveFarRock(Random.insideUnitSphere * 900f, Random.rotationUniform, Random.Range(0.5f, 30f), 0, 0, 0);
                sorter.Set(slot, look, rock);
                if (slot % 7 == 0)
                    sorter.Remove(slot);
                else
                    Expect(expected, look, rock, shown);
            }

            Sort(sorter, shown);

            Assert.Greater(expected.Values.Sum(places => places.Count), 300);
            for (int look = 0; look < HEIGHTS.Length; look++)
                for (int lod = 0; lod < HEIGHTS[look].Length; lod++)
                    AssertGroup(sorter, look, lod, expected.TryGetValue((look, lod), out List<Matrix4x4> places) ? places : new());
        }

        [Test]
        public void Clear_LeavesNothingToDraw() {
            using var sorter = new DiveFarRockSorter();
            int look = sorter.AddLook(HEIGHTS[1]);
            sorter.Set(0, look, new DiveFarRock(_eye.transform.position + _eye.transform.forward * 50f, Quaternion.identity, 5f, 0, 0, 0));
            Sort(sorter, 1f);
            Assert.AreEqual(1, sorter.RangeOf(look, 0).count);

            sorter.Clear();
            Sort(sorter, 1f);
            Assert.AreEqual(0, sorter.RangeOf(look, 0).count);
        }

        private void Expect(Dictionary<(int, int), List<Matrix4x4>> expected, int look, in DiveFarRock rock, float shown) {
            float distance = Vector3.Distance(rock.Position, _eye.transform.position);
            Vector3 position = rock.Position;
            float radius = rock.Size + distance * MARGIN;
            if (_planes.Any(plane => plane.GetDistanceToPoint(position) < -radius))
                return;

            float height = rock.Size * shown * ScreenShare() / distance;
            int lod = System.Array.FindIndex(HEIGHTS[look], least => height >= least);
            if (lod < 0)
                return;

            if (expected.TryGetValue((look, lod), out List<Matrix4x4> places) == false)
                expected.Add((look, lod), places = new List<Matrix4x4>());
            places.Add(Matrix4x4.TRS(rock.Position, rock.Rotation, Vector3.one * rock.Size) * Matrix4x4.Scale(Vector3.one * shown));
        }

        private static void AssertGroup(DiveFarRockSorter sorter, int look, int lod, List<Matrix4x4> expected) {
            (int first, int count) = sorter.RangeOf(look, lod);
            Assert.AreEqual(expected.Count, count, $"look {look} LOD {lod}");
            for (int i = 0; i < count; i++)
                for (int cell = 0; cell < 16; cell++)
                    Assert.AreEqual(expected[i][cell], sorter.Gathered[first + i][cell], 0.001f);
        }

        private void Sort(DiveFarRockSorter sorter, float shown) {
            using var planes = new NativeArray<float4>(
                _planes.Select(plane => new float4(plane.normal, plane.distance)).ToArray(), Allocator.TempJob);
            sorter.Sort(new DiveFarRockView {
                Planes = planes, Eye = _eye.transform.position, ScreenShare = ScreenShare(), Shown = shown, Margin = MARGIN
            });
        }

        private float ScreenShare() =>
            DiveFarRockLodRule.ScreenShare(_camera.fieldOfView, 1f);
    }
}
