using Features.DioramaModule.Level;
using NUnit.Framework;
using UnityEngine;

namespace Features.DioramaModule.Editor.Tests {
    public sealed class DioramaLevelTests {
        private static readonly Vector2 HALF_SIZE = new(1f, 1f);

        private static readonly DioramaGround GROUND = new() {
            MoatStart = -4f, MoatEnd = 4f, FarEnd = 12f, HalfDepth = 4f, MoatFloor = -4f, FarBank = 3f
        };

        [TestCase(1.2f)]
        [TestCase(1.78f)]
        [TestCase(2.4f)]
        public void WhenTheViewStandsBeforeTheGlass_ThenItSeesNothingButGlass(float viewAspect) {
            Vector2 glass = new(2.3f, 1.42f);
            float distance = DioramaSeamMath.ScreenDistance(glass, viewAspect, 60f);
            float height = 2f * distance * Mathf.Tan(30f * Mathf.Deg2Rad);

            Assert.LessOrEqual(height, glass.y + 0.001f);
            Assert.LessOrEqual(height * viewAspect, glass.x + 0.001f);
        }

        // The share of the glass the view sees is the share of the picture that the level's own view shows.
        [TestCase(1.2f)]
        [TestCase(1.78f)]
        [TestCase(2.4f)]
        public void WhenTheViewCutsToTheLevel_ThenThePictureIsTheSame(float viewAspect) {
            Vector2 glass = new(2.3f, 1.42f);
            float seen = 2f * DioramaSeamMath.ScreenDistance(glass, viewAspect, 60f) * Mathf.Tan(30f * Mathf.Deg2Rad);
            float paint = DioramaSeamMath.PaintFieldOfView(glass, viewAspect, 20f);
            float shown = Mathf.Tan(10f * Mathf.Deg2Rad) / Mathf.Tan(paint * 0.5f * Mathf.Deg2Rad);

            Assert.AreEqual(seen / glass.y, shown, 0.001f);
        }

        [TestCase(-20f, -3f)]
        [TestCase(3.8f, 3f)]
        [TestCase(4.2f, 5f)]
        [TestCase(20f, 11f)]
        public void WhenTheCrateIsHeldAnywhere_ThenItFitsWholeOnOneSide(float held, float expected) =>
            Assert.AreEqual(expected, GROUND.Fit(new Vector2(held, 0f), HALF_SIZE).x, 0.001f);

        [Test]
        public void WhenTheCrateIsOverTheMoat_ThenItRestsOnItsFloor() {
            Assert.AreEqual(-4f, GROUND.RestHeight(new Vector2(0f, 0f)));
            Assert.AreEqual(3f, GROUND.RestHeight(new Vector2(6f, 0f)));
        }

        [Test]
        public void WhenTheCrateFalls_ThenWaterSlowsItAndItStopsOnTheFloor() {
            var fall = new DioramaCrateFall(30f, 5f);
            float height = 5f;
            float slowest = 0f;
            for (int i = 0; i < 400; i++) {
                float next = fall.Step(height, -4f, -1f, Mathf.Infinity, 0.01f);
                if (height < -1f)
                    slowest = Mathf.Max(slowest, height - next);
                height = next;
            }

            Assert.AreEqual(-4f, height);
            Assert.LessOrEqual(slowest, 0.0501f);
        }

        [Test]
        public void WhenTheCrateIsLowerThanTheFarBank_ThenItStaysInTheMoat() {
            var ground = new DioramaGround { MoatStart = -4.5f, MoatEnd = 4.5f, FarEnd = 12.5f, HalfDepth = 4f, FarBank = 3f };
            var halfSize = new Vector2(1f, 1f);

            Assert.AreEqual(new Vector2(3.5f, 1f), ground.Pass(new Vector2(8f, 1f), halfSize, 2.9f));
            Assert.AreEqual(new Vector2(8f, 1f), ground.Pass(new Vector2(8f, 1f), halfSize, 3f));
        }

        [Test]
        public void WhenThereIsARider_ThenTheCrateMovesNoFasterThanTheRiderCanTake() {
            var carry = new DioramaCrateCarry();
            var pose = new Pose(Vector3.zero, Quaternion.identity);
            var target = new Vector3(8f, 8f, 0f);
            for (int i = 0; i < 250; i++) {
                Pose next = carry.Step(pose, target, true, 0.02f);
                Assert.LessOrEqual(Vector3.Distance(pose.position, next.position), carry.RiddenMaxSpeed * 0.02f * 1.05f);
                Assert.LessOrEqual(Quaternion.Angle(Quaternion.identity, next.rotation), 4.5f);
                pose = next;
            }

            Assert.Less(Vector3.Distance(target, pose.position), 0.05f);
        }
    }
}
