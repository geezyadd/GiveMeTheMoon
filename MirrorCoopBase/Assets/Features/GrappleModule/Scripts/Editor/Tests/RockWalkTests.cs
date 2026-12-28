using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class RockWalkTests {
        private const string REMAINS = "Assets/Features/DiveModule/GameResources/Planet/DivePlanetRemains.prefab";
        private const float STAND_HEIGHT = 0.8f;
        // One physics step at the default Walk Screen Follow Seconds.
        private const float SCREEN_SHARE = 0.125f;

        private GameObject _rock;

        [SetUp]
        public void SetUp() {
            _rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _rock.transform.localScale = Vector3.one * 4f;
            // The collider takes the new scale only with the physics scene.
            Physics.SyncTransforms();
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_rock);

        [Test]
        public void ForwardOnAFloorIsTheLevelViewForward() =>
            AssertAlong(Vector3.forward, Walk(Vector2.up, Quaternion.Euler(40f, 0f, 0f), Vector3.up));

        [Test]
        public void ForwardOnAWallTheViewLooksAtGoesUpTheScreen() =>
            AssertAlong(Vector3.up, Walk(Vector2.up, Quaternion.identity, Vector3.back));

        [Test]
        public void KeysUnderARockKeepTheirScreenDirections() {
            AssertAlong(Vector3.forward, Walk(Vector2.up, Quaternion.identity, Vector3.down));
            AssertAlong(Vector3.right, Walk(Vector2.right, Quaternion.identity, Vector3.down));
        }

        [Test]
        public void DirectionLiesOnTheSurfaceAndIsNeverLostWhereverTheViewLooks() {
            for (int pitch = -85; pitch <= 85; pitch += 17)
            for (int yaw = 0; yaw < 360; yaw += 30)
            foreach (Vector3 normal in new[] { Vector3.up, Vector3.down, Vector3.right, Vector3.back })
            foreach (Vector2 stick in new[] { Vector2.up, Vector2.right }) {
                Vector3 direction = Walk(stick, Quaternion.Euler(pitch, yaw, 0f), normal);
                Assert.AreEqual(1f, direction.magnitude, 0.001f, $"pitch {pitch} yaw {yaw} normal {normal} stick {stick}");
                Assert.AreEqual(0f, Vector3.Dot(direction, normal), 0.001f);
            }
        }

        [Test]
        public void WalkingStraightGoesAllTheWayRoundTheRock() {
            RockWalkSurface surface = new();
            surface.Set(_rock);
            Vector3 point = Vector3.up * 2f;
            Vector3 normal = Vector3.up;
            Vector3 direction = Vector3.forward;
            bool wasUnder = false;
            float maxTurn = 0f;
            for (int i = 0; i < 600; i++) {
                Vector3 before = normal;
                Assert.IsTrue(surface.TryStep(ref point, ref normal, direction * 0.05f, STAND_HEIGHT));
                direction = Quaternion.FromToRotation(before, normal) * direction;
                maxTurn = Mathf.Max(maxTurn, Vector3.Angle(before, normal));
                wasUnder |= Vector3.Angle(normal, Vector3.down) < 1f;
                if (wasUnder && Vector3.Angle(normal, Vector3.up) < 1f && point.z >= 0f)
                    break;
            }

            Assert.IsTrue(wasUnder);
            Assert.Less(Vector3.Distance(point, Vector3.up * 2f), 0.15f);
            Assert.Less(maxTurn, 5f, "The normal jumped at an edge.");
        }

        [Test]
        public void HeldForwardGoesRoundTheRockUnderALevelView() {
            RockWalkSurface surface = new();
            surface.Set(_rock);
            RockWalkFrame keys = new();
            Vector3 point = Vector3.up * 2f;
            Vector3 normal = Vector3.up;
            float turned = 0f;
            for (int i = 0; i < 430; i++) {
                Vector3 before = normal;
                Vector3 direction = keys.Read(Vector2.up, Vector3.forward, Vector3.right, normal, SCREEN_SHARE);
                Assert.IsTrue(surface.TryStep(ref point, ref normal, direction * 0.05f, STAND_HEIGHT));
                keys.Turn(Quaternion.FromToRotation(before, normal));
                turned += Vector3.SignedAngle(before, normal, Vector3.right);
            }

            Assert.Greater(turned, 355f);
        }

        // The planet's own remains, hollow shapes no convex collider fits: a held key never loses the surface or the height.
        [TestCase("High arch")]
        [TestCase("Mantle")]
        [TestCase("Deep span")]
        [TestCase("Zenith")]
        public void WalkingOverAStillRockKeepsToItsSurface(string rockName) {
            var remains = AssetDatabase.LoadAssetAtPath<GameObject>(REMAINS);
            MeshCollider still = remains.GetComponentsInChildren<MeshCollider>(true).First(rock => rock.name == rockName);
            RockWalkSurface surface = new();
            surface.Set(new RockGround(still));
            RockWalkMesh mesh = new();
            mesh.Set(still);
            Vector3[] vertices = still.sharedMesh.vertices;
            int[] triangles = still.sharedMesh.triangles;
            Matrix4x4 place = still.transform.localToWorldMatrix;
            for (int start = 0; start < triangles.Length / 3; start += triangles.Length / 24) {
                Vector3 a = place.MultiplyPoint3x4(vertices[triangles[start * 3]]);
                Vector3 b = place.MultiplyPoint3x4(vertices[triangles[start * 3 + 1]]);
                Vector3 c = place.MultiplyPoint3x4(vertices[triangles[start * 3 + 2]]);
                Vector3 point = (a + b + c) / 3f;
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                Vector3 direction = (b - a).normalized;
                float walked = 0f;
                for (int i = 0; i < 400; i++) {
                    Vector3 before = normal;
                    Vector3 centre = point + normal * STAND_HEIGHT;
                    Assert.IsTrue(surface.TryStep(ref point, ref normal, direction * 0.15f, STAND_HEIGHT), $"start {start} step {i}");
                    direction = Vector3.ProjectOnPlane(Quaternion.FromToRotation(before, normal) * direction, normal).normalized;
                    walked += Vector3.Distance(centre, point + normal * STAND_HEIGHT);
                    Assert.Less(Vector3.Distance(centre, point + normal * STAND_HEIGHT), 0.6f, $"start {start} step {i}: the body jumped");
                    Assert.IsTrue(mesh.TryClosest(point + normal * 0.1f, 0.2f, out _), $"start {start} step {i}: off the surface");
                }

                Assert.Greater(walked, 5f, $"start {start}: stuck");
            }
        }

        [Test]
        public void TurningTheViewTurnsAHeldWalk() {
            RockWalkFrame keys = new();
            keys.Read(Vector2.up, Vector3.forward, Vector3.right, Vector3.up, SCREEN_SHARE);

            AssertAlong(Vector3.right, keys.Read(Vector2.up, Vector3.right, Vector3.back, Vector3.up, SCREEN_SHARE));
        }

        // Minutes over a round rock with the keys never all up and the view turning: wherever the screen's direction has been
        // clear for a while, the key leads along it (or against it, past the far side), not somewhere between.
        [TestCase(0f, 1f)]
        [TestCase(1f, 1f)]
        [TestCase(1f, 0f)]
        public void ALongHeldWalkStaysOnTheScreensDirection(float stickX, float stickY) {
            RockWalkFrame keys = new();
            Vector3 normal = Vector3.up;
            float clearSeconds = 0f;
            int checkedSteps = 0;
            for (int i = 0; i < 12000; i++) {
                float seconds = i * 0.02f;
                Quaternion view = Quaternion.Euler(15f, 70f * Mathf.Sin(seconds * 0.7f) + seconds * 5f, 0f);
                Vector3 forward = view * Vector3.forward;
                Vector3 right = view * Vector3.right;
                Vector3 walk = keys.Read(new Vector2(stickX, stickY), forward, right, normal, SCREEN_SHARE);
                Assert.AreEqual(0f, Vector3.Dot(walk, normal), 0.001f);

                RockWalkDirection screen = RockWalkDirection.On(forward, right, normal);
                clearSeconds = screen.RightClarity > 0.6f ? clearSeconds + 0.02f : 0f;
                if (clearSeconds > 1f) {
                    checkedSteps++;
                    Vector3 same = (screen.Forward * stickY + screen.Right * stickX).normalized;
                    Vector3 mirrored = (screen.Forward * stickY - screen.Right * stickX).normalized;
                    float share = Mathf.Max(Mathf.Abs(Vector3.Dot(walk, same)), Mathf.Abs(Vector3.Dot(walk, mirrored)));
                    Assert.Greater(share, Mathf.Cos(20f * Mathf.Deg2Rad), $"step {i} normal {normal}");
                }

                Vector3 next = (normal + walk * 0.02f).normalized;
                keys.Turn(Quaternion.FromToRotation(normal, next));
                normal = next;
            }

            Assert.Greater(checkedSteps, 500);
        }

        [Test]
        public void AKeyPressedWhileAnotherIsHeldTakesTheScreensDirection() {
            RockWalkFrame keys = new();
            keys.Read(Vector2.up, Vector3.forward, Vector3.right, Vector3.up, 0f);
            keys.Turn(Quaternion.AngleAxis(60f, Vector3.up));
            keys.Read(Vector2.one, Vector3.forward, Vector3.right, Vector3.up, 0f);

            AssertAlong(Vector3.right, keys.Read(Vector2.right, Vector3.forward, Vector3.right, Vector3.up, 0f));
        }

        private static Vector3 Walk(Vector2 stick, Quaternion view, Vector3 normal) =>
            RockWalkDirection.From(stick, view * Vector3.forward, view * Vector3.right, normal);

        private static void AssertAlong(Vector3 expected, Vector3 actual) =>
            Assert.Less(Vector3.Angle(expected, actual), 1f, $"{actual}");
    }
}
