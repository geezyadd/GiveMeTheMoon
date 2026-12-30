using System;
using System.Linq;
using Features.PlaneModule.Yellow;
using Features.PlaneModule.Yellow.Note;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class YellowPlaneTests {
        private static readonly Vector3 Center = new(500f, 20f, -300f);

        private readonly YellowPlaneSettings _settings = new();

        [Test]
        public void ItStaysFarFromThePlatformAndGoesAroundWhatIsThere([Values(1, 2, 3)] int seed) {
            Vector4[] rocks = Rocks(seed);
            Vector3[] line = YellowPlaneFlyBy.Search(Center, _settings, (point, room) => rocks.Any(rock => Vector3.Distance(point, rock) < rock.w + room), 0.3f).Last();
            Assert.GreaterOrEqual(line.Min(point => Vector3.Distance(point, Center)), _settings.PassDistance);
            Assert.AreEqual(0, line.Count(point => rocks.Any(rock => Vector3.Distance(point, rock) < rock.w + _settings.LeastRoom)));
        }

        [TestCase(0f)]
        [TestCase(0.5f)]
        [TestCase(0.99f)]
        public void PassesOnTheOpenSide(float share) {
            Vector3[] line = YellowPlaneFlyBy.Search(Center, _settings, (_, _) => false, share).Last();
            Vector3 nearest = line.OrderBy(place => Vector3.Distance(place, Center)).First() - Center;
            float side = Mathf.Atan2(nearest.x, nearest.z) * Mathf.Rad2Deg;
            Assert.LessOrEqual(Mathf.Abs(Mathf.DeltaAngle(side, _settings.PassSide)), _settings.PassSideSpread + 1f);
        }

        [Test]
        public void FliesNoseFirstAtItsSpeedFromEndToEnd() {
            YellowPlanePass pass = new() { StartTime = 1d, From = Center, To = Center + new Vector3(300f, 0f, 400f) };
            Assert.AreEqual(500f, pass.Length, 0.01f);
            Assert.AreEqual(pass.From, pass.PoseAt(0f, _settings).position);
            Assert.AreEqual(_settings.Speed, Vector3.Distance(pass.PoseAt(2f, _settings).position, pass.PoseAt(3f, _settings).position), 0.01f);
            Assert.Less(Vector3.Distance(pass.To, pass.PoseAt(pass.Length / _settings.Speed, _settings).position), 0.01f);
            Assert.Less(Vector3.Angle(pass.To - pass.From, pass.PoseAt(2f, _settings).rotation * Vector3.forward), 0.1f);
        }

        [Test]
        public void TheNoteIsDroppedOnceThePlaneFliesAway() {
            YellowPlanePassWatch watch = new(45f);
            foreach (float distance in new[] { 160f, 90f, 40f, 28f })
                Assert.IsFalse(watch.HasJustPassed(distance));
            Assert.IsTrue(watch.HasJustPassed(29f));

            // The next flight: far off it drops nothing.
            watch.Reset();
            foreach (float distance in new[] { 310f, 300f, 330f })
                Assert.IsFalse(watch.HasJustPassed(distance));
        }

        [Test]
        public void TheNoteFliesFromThePlaneToItsPlace() {
            Vector3 from = new(10f, 10f, -26f);
            Vector3 to = new(2f, 2f, -16f);
            Assert.AreEqual(from, YellowPlaneNoteMotion.PlaceAt(from, to, 0f, 5f));
            Assert.AreEqual(to, YellowPlaneNoteMotion.PlaceAt(from, to, 60f, 5f));
        }

        // Some 60 m from one to the next, none at the platform.
        private static Vector4[] Rocks(int seed) {
            Random random = new(seed);
            float Next(float reach) => (float)(random.NextDouble() * 2d - 1d) * reach;
            return Enumerable.Range(0, 160).Select(_ => new Vector4(Next(300f), Next(60f), Next(300f), 2f + (float)random.NextDouble() * 4f))
                .Where(rock => ((Vector3)rock).magnitude > 60f)
                .Select(rock => new Vector4(rock.x + Center.x, rock.y + Center.y, rock.z + Center.z, rock.w)).ToArray();
        }
    }
}
