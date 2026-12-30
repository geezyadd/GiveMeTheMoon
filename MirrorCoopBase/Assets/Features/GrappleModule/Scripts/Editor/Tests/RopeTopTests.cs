using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class RopeTopTests {
        private const float STAND_HEIGHT = 1.2f;

        private GameObject _plane;
        private RopeTop _top;

        // A wing across, a spine behind it, turned and leant as a flying plane.
        [SetUp]
        public void SetUp() {
            _plane = new GameObject("Plane");
            _plane.transform.SetPositionAndRotation(new Vector3(20f, 5f, -8f), Quaternion.Euler(4f, 70f, 10f));
            _top = _plane.AddComponent<RopeTop>();
            typeof(RopeTop).GetField("_strips", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(_top, new[] {
                new RopeTop.Strip(new Vector2(-11f, 0.6f), new Vector2(11f, 3.4f), 2.7f, 2.8f),
                new RopeTop.Strip(new Vector2(-0.6f, -4.5f), new Vector2(0.6f, 0.6f), 1.5f, 2.6f)
            });
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_plane);

        [Test]
        public void WhereverTheRopeHitsFromBelowThePlayerLandsOnTheWingClearOfTheBody() {
            foreach (Vector3 hit in new[] { new Vector3(0f, -2f, 0f), new Vector3(-2f, -2.4f, 5f), new Vector3(30f, 1f, 2f) }) {
                Vector3 landing = _top.LandingFor(World(hit), World(new Vector3(1f, -15f, 3f)));
                Assert.That(Mathf.Abs(landing.x), Is.InRange(3.5f, 9.5f));
                Assert.AreEqual(2f, landing.z, 0.01f);
            }
        }

        [Test]
        public void FromAboveThePlayerLandsWhereTheRopeHits() {
            Vector3 landing = _top.LandingFor(World(new Vector3(0.2f, 1.9f, -2f)), World(new Vector3(6f, 4f, 2f)));
            Assert.Less(Mathf.Abs(landing.x - 0.2f) + Mathf.Abs(landing.z + 2f), 0.01f);
        }

        [Test]
        public void TheFlightFromBelowGoesRoundTheWingAndEndsOnIt([Values(-14f, -1f, 1f, 15f)] float z) {
            Vector3 spot = new(5f, 2.75f + STAND_HEIGHT, 2f);
            Vector3 body = new(4f, -12f, z);
            for (int i = 0; i < 400 && Vector3.Distance(body, spot) > 0.2f; i++) {
                Vector3 aim = _plane.transform.InverseTransformPoint(_top.AimAt(World(body), World(spot)));
                Vector3 next = Vector3.MoveTowards(body, aim, 0.1f);
                bool isThroughTheWing = body.y < 2.7f && next.y >= 2.7f && next.z > 0f && next.z < 4f;
                Assert.IsFalse(isThroughTheWing, $"through the wing at {next}");
                body = next;
            }

            Assert.Less(Vector3.Distance(body, spot), 0.25f);
        }

        [Test]
        public void AWalkNeverLeavesTheTopNorTurnsOver([Values(0f, 45f, 90f, 200f, 300f)] float heading) {
            RockWalkSurface surface = new();
            typeof(RockWalkSurface).GetField("_top", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(surface, _top);
            Vector3 point = World(new Vector3(0f, 2.75f, 2f));
            Vector3 normal = _plane.transform.up;
            Vector3 step = _plane.transform.rotation * Quaternion.Euler(0f, heading, 0f) * Vector3.forward * 0.1f;
            for (int i = 0; i < 300; i++) {
                Assert.IsTrue(surface.TryStep(ref point, ref normal, step, STAND_HEIGHT));
                Vector3 local = _plane.transform.InverseTransformPoint(point);
                Assert.Less(Vector3.Distance(local, _top.Closest(local)), 0.01f);
                Assert.Less(Vector3.Angle(normal, _plane.transform.up), 0.01f);
            }
        }

        private Vector3 World(Vector3 local) =>
            _plane.transform.TransformPoint(local);
    }
}
