using System;
using System.Collections.Generic;
using System.Linq;
using Features.PlaneModule.Yellow;
using Features.PlaneModule.Yellow.Note;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class YellowPlaneTests {
        private static readonly Vector3 Center = new(500f, 20f, -300f);

        private static readonly Vector3 Island = Center + new Vector3(260f, -42f, -219f);

        private readonly YellowPlaneSettings _settings = new();

        [TestCase(0f)]
        [TestCase(0.5f)]
        [TestCase(0.99f)]
        public void PassesTheEmptyPlatformAtItsDistanceAndHeight(float share) {
            YellowPlaneRoute route = new(Course(Array.Empty<Vector4>()).Choose(Past(share), Beside).Points);
            Vector3 nearest = Places(route).OrderBy(place => Vector3.Distance(place, Center)).First() - Center;
            Assert.AreEqual(_settings.PassHeight, nearest.y, 0.1f);
            Assert.AreEqual(_settings.PassDistance, new Vector2(nearest.x, nearest.z).magnitude, 0.5f);
        }

        [Test]
        public void FliesNoseFirstAtAnEvenSpeed() {
            YellowPlaneRoute route = new(Course(Rocks(1)).Choose(Past(0f), Beside).Points);
            for (float at = 5f; at < route.Length - 5f; at += 3f) {
                Vector3 step = route.PlaceAt(at + 1f) - route.PlaceAt(at);
                Assert.AreEqual(1f, step.magnitude, 0.03f);
                Assert.Less(Vector3.Angle(step, route.PoseAt(at + 0.5f, _settings, 0f).rotation * Vector3.forward), 3f);
            }
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void GoesAroundTheRocks(int seed) {
            Vector4[] rocks = Rocks(seed);
            YellowPlaneRoute route = new(Course(rocks).Choose(Past(0f), Beside).Points);
            // The smooth way cuts the corners between the points a little.
            const float cut = 2f;
            foreach (Vector3 place in Places(route))
                foreach (Vector4 rock in rocks)
                    Assert.Greater(Vector3.Distance(place, rock) - rock.w, _settings.LeastRoom - cut);
        }

        [TestCase(0f)]
        [TestCase(0.5f)]
        [TestCase(0.99f)]
        public void PassesOnTheOpenSide(float share) {
            YellowPlaneRoute route = new(Course(Array.Empty<Vector4>()).Choose(Past(share), Beside).Points);
            Vector3 nearest = Places(route).OrderBy(place => Vector3.Distance(place, Center)).First() - Center;
            float side = Mathf.Atan2(nearest.x, nearest.z) * Mathf.Rad2Deg;
            Assert.LessOrEqual(Mathf.Abs(Mathf.DeltaAngle(side, _settings.PassSide)), _settings.PassSideSpread + 1f);
        }

        [Test]
        public void EndsBesideTheIslandAndNeverComesTooNear([Values(0, 1, 2, 3)] int seed, [Values(0f, 0.5f, 0.99f)] float share) {
            Vector4 island = Island;
            island.w = 17f;
            YellowPlaneRoute route = new(Course(Rocks(seed).Where(rock => Vector3.Distance(rock, Island) > 46f).Append(island).ToArray())
                .Choose(Past(share), Beside).Points);
            Assert.That(Vector3.Distance(route.PlaceAt(route.Length), Island), Is.InRange(26f, 40f));
            Assert.Greater(Places(route).Min(place => Vector3.Distance(place, Island)), 25f);
        }

        [Test]
        public void CirclesTheIslandRoundAfterRoundWithNoKink() {
            YellowPlaneRoute route = ToCircle(out _);
            Assert.IsTrue(route.IsEndless);
            for (float at = route.CircleStart + 10f; at < route.CircleStart + route.CircleLength * 2.5f; at += 1f) {
                Vector3 place = route.PlaceAt(at) - Island;
                Assert.AreEqual(_settings.ArriveDistance, new Vector2(place.x, place.z).magnitude, 0.6f);
                Assert.AreEqual(1f, Vector3.Distance(route.PlaceAt(at), route.PlaceAt(at + 1f)), 0.03f);
                Assert.Less(Vector3.Angle(route.DirectionAt(at), route.DirectionAt(at + 1f)), 4f);
            }
        }

        [Test]
        public void LeavesItsCircleWhereItIsAndEndsBesideThePlatform([Values(0f, 0.3f, 0.6f, 0.95f)] float shareFlown) {
            YellowPlaneRoute circling = ToCircle(out YellowPlaneCircle circle);
            YellowPlaneWay way = Course(Array.Empty<Vector4>()).Choose(YellowPlaneStart.OffCircle(circle, Center, shareFlown),
                new YellowPlaneEnd(Center, _settings.ArriveHeight, _settings.GoneAfter));
            YellowPlaneRoute leaving = new(circle.Leave(way.Points, way.Start.CirclePoint, shareFlown));

            // It turns off soon: no more than half a round after it is sent.
            int points = Enumerable.Range(YellowPlaneCircle.SoonestLeave(shareFlown), YellowPlaneCircle.Points)
                .First(point => point % YellowPlaneCircle.Points == way.Start.CirclePoint);
            Assert.LessOrEqual(points - shareFlown * YellowPlaneCircle.Points, YellowPlaneCircle.Points / 2f);

            float now = shareFlown * circling.CircleLength;
            for (float at = 0f; at < now + 10f; at += 2f) {
                float round = circling.CircleStart + circling.CircleLength * 3f;
                Assert.Less(Vector3.Distance(circling.PlaceAt(round + at), leaving.PlaceAt(at)), 0.02f);
            }

            Assert.That(Vector3.Distance(leaving.PlaceAt(leaving.Length), Center), Is.InRange(28f, 38f));
            for (float at = 2f; at < leaving.Length - 3f; at += 1f)
                Assert.Less(Vector3.Angle(leaving.DirectionAt(at), leaving.DirectionAt(at + 1f)), 6f);
        }

        [TestCase(0, 0, true, 5f)]
        [TestCase(2, 0, true, null)]
        [TestCase(2, 2, true, null)]
        [TestCase(2, 0, false, null)]
        [TestCase(2, 1, false, 10f)]
        [TestCase(2, 2, false, 0f)]
        public void WaitsForTheCartridgeAndThePlayers(int near, int aboard, bool isCartridgeOnIsland, float? expected) =>
            Assert.AreEqual(expected, YellowPlaneStayRule.SecondsToLeave(near, aboard, isCartridgeOnIsland, _settings));

        [Test]
        public void TheNoteIsDroppedOnceThePlaneFliesAway() {
            YellowPlanePassWatch watch = new(45f);
            foreach (float distance in new[] { 160f, 90f, 40f, 28f })
                Assert.IsFalse(watch.HasJustPassed(distance));
            Assert.IsTrue(watch.HasJustPassed(29f));

            // Around the island, far from the platform.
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

        [Test]
        public void LeansIntoItsTurn() {
            Vector3[] rightTurn = Enumerable.Range(0, 12).Select(i => new Vector3(-Mathf.Cos(i * 0.2f), 0f, Mathf.Sin(i * 0.2f)) * 60f).ToArray();
            YellowPlaneRoute route = new(rightTurn);
            // At a moment where the sway adds nothing.
            Assert.Less((route.PoseAt(route.Length * 0.5f, _settings, 0f).rotation * Vector3.right).y, -0.1f);
        }

        [Test]
        public void SpeedsUpAndIsSlowAgainWhereItShould([Values(60f, 400f)] float slowAgainAt) {
            YellowPlanePace pace = YellowPlanePace.Steady(_settings.Speed).SpeedUp(3f, slowAgainAt, _settings.FastSpeed, _settings.Acceleration);
            const float step = 0.02f;
            float fastest = 0f;
            float speed = _settings.Speed;
            for (float at = 0f; at < 60f; at += step) {
                float now = (pace.MetersAt(at + step) - pace.MetersAt(at)) / step;
                Assert.Less(Mathf.Abs(now - speed), _settings.Acceleration * step * 2f + 0.05f);
                if (at < 3f - step || pace.MetersAt(at) > slowAgainAt)
                    Assert.AreEqual(_settings.Speed, now, 0.05f);
                fastest = Mathf.Max(fastest, now);
                speed = now;
            }

            Assert.LessOrEqual(fastest, _settings.FastSpeed + 0.05f);
            Assert.Greater(fastest, _settings.Speed + 1f);
            Assert.AreEqual(slowAgainAt + 50f, pace.MetersAt(pace.SecondsAt(slowAgainAt + 50f)), 0.01f);
        }

        [Test]
        public void TheFirstFlightStaysFarFromThePlatformAndGoesAroundWhatIsThere() {
            Vector4[] rocks = Rocks(1);
            Vector3[] line = YellowPlaneIntro.Search(Center, _settings, (point, room) => rocks.Any(rock => Vector3.Distance(point, rock) < rock.w + room), 0.3f).Last();
            Assert.GreaterOrEqual(line.Min(point => Vector3.Distance(point, Center)), _settings.IntroDistance);
            Assert.AreEqual(0, line.Count(point => rocks.Any(rock => Vector3.Distance(point, rock) < rock.w + _settings.LeastRoom)));
        }

        private YellowPlaneEnd Beside => new(Island, _settings.CircleHeight, 0f);

        private IEnumerable<YellowPlaneStart> Past(float share) =>
            YellowPlaneStart.PastPlatform(Center, _settings, share);

        private YellowPlaneRoute ToCircle(out YellowPlaneCircle circle) {
            YellowPlaneWay way = Course(Array.Empty<Vector4>()).Choose(YellowPlaneStart.ToIsland(Island, Center, _settings, 0f), Beside);
            circle = new YellowPlaneCircle(Island, way.EndPlace, way.EndHeading);
            return new YellowPlaneRoute(circle.Join(way.Points), YellowPlaneCircle.Points);
        }

        private YellowPlaneCourse Course(Vector4[] rocks) =>
            new(_settings, (point, room) => rocks.Any(rock => Vector3.Distance(point, rock) < rock.w + room));

        private static IEnumerable<Vector3> Places(YellowPlaneRoute route) {
            for (float at = 0f; at <= route.Length; at += 0.5f)
                yield return route.PlaceAt(at);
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
