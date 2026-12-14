using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveAsteroidCrackTests {
        private const float RADIUS = 1f;

        private static bool OnSphere(Vector3 near, out Vector3 point, out Vector3 normal) {
            normal = near.normalized;
            point = normal * RADIUS;
            return true;
        }

        [Test]
        public void WhenAHitLandsNearACrack_ThenItDeepensTheNearestOne() {
            var cracks = new List<DiveAsteroidCrack> {
                new(new Vector3(1f, 0f, 0f), 5f),
                new(new Vector3(0f, 1f, 0f), 5f),
            };

            Assert.AreEqual(1, DiveAsteroidCrackRule.CrackAt(cracks, new Vector3(0.1f, 0.95f, 0f), 0.3f));
            Assert.AreEqual(-1, DiveAsteroidCrackRule.CrackAt(cracks, new Vector3(0f, 0f, 1f), 0.3f));
        }

        [Test]
        public void WhenDamageGoesIntoACrack_ThenItGrowsFromTheLeastToFull() {
            Assert.AreEqual(0f, DiveAsteroidCrackRule.Growth(0f, 100f, 0.35f, 0.25f));
            Assert.AreEqual(0.25f, DiveAsteroidCrackRule.Growth(0.0001f, 100f, 0.35f, 0.25f), 0.001f);
            Assert.AreEqual(1f, DiveAsteroidCrackRule.Growth(35f, 100f, 0.35f, 0.25f));
            Assert.AreEqual(1f, DiveAsteroidCrackRule.Growth(80f, 100f, 0.35f, 0.25f));
        }

        [Test]
        public void WhenACrackIsLaid_ThenItsLinesFollowTheSurfaceFromTheStart() {
            Vector3 start = Vector3.up;
            var pattern = new DiveAsteroidCrackPattern(start, Vector3.up, 7, 0.6f, 0.1f, OnSphere);

            Assert.GreaterOrEqual(pattern.Lines.Count, 2);
            foreach (List<DiveAsteroidCrackPoint> line in pattern.Lines) {
                Assert.Greater(line.Count, 1);
                float share = -1f;
                foreach (DiveAsteroidCrackPoint point in line) {
                    Assert.AreEqual(RADIUS, point.Point.magnitude, 0.001f);
                    Assert.GreaterOrEqual(point.Share, share);
                    Assert.LessOrEqual(point.Share, 1f);
                    share = point.Share;
                }
            }
            Assert.AreEqual(start, pattern.Lines[0][0].Point);
        }

        [Test]
        public void WhenTheSameSeedLaysACrack_ThenItIsTheSame() {
            var first = new DiveAsteroidCrackPattern(Vector3.up, Vector3.up, 11, 0.6f, 0.1f, OnSphere);
            var second = new DiveAsteroidCrackPattern(Vector3.up, Vector3.up, 11, 0.6f, 0.1f, OnSphere);

            Assert.AreEqual(first.Lines.Count, second.Lines.Count);
            for (int i = 0; i < first.Lines.Count; i++) {
                Assert.AreEqual(first.Lines[i].Count, second.Lines[i].Count);
                Assert.AreEqual(first.Lines[i][^1].Point, second.Lines[i][^1].Point);
            }
        }

        [Test]
        public void WhenACrackIsHalfGrown_ThenTheMeshDrawsLessOfIt() {
            var pattern = new DiveAsteroidCrackPattern(Vector3.up, Vector3.up, 3, 0.6f, 0.1f, OnSphere);
            var builder = new DiveAsteroidCrackMesh();
            var half = new Mesh();
            var full = new Mesh();

            builder.Build(half, new[] { pattern }, new[] { 0.5f }, 0.03f, 0.01f);
            builder.Build(full, new[] { pattern }, new[] { 1f }, 0.03f, 0.01f);

            Assert.Greater(half.triangles.Length, 0);
            Assert.Greater(full.triangles.Length, half.triangles.Length);
            Object.DestroyImmediate(half);
            Object.DestroyImmediate(full);
        }
    }
}
