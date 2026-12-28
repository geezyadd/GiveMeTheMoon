using NUnit.Framework;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneSlideTests {
        private readonly PlaneSlideSettings _settings = new();

        [TestCase(0f)]
        [TestCase(20f)]
        [TestCase(60f)]
        [TestCase(85f)]
        public void WhateverTheAngle_ItLeavesTheSurfaceFastEnough(float degrees) {
            Vector3 velocity = Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * 50f;
            Vector3 after = new PlaneSlide(_settings).Touch(velocity, Vector3.up, Vector3.back);

            Assert.Greater(Vector3.Dot(after, Vector3.back), 0f);
            Assert.GreaterOrEqual(after.magnitude, _settings.LeastSpeed - 0.01f);
        }

        [Test]
        public void AGraze_KeepsMoreSpeedThanAHitStraightOn() {
            float graze = new PlaneSlide(_settings).Touch(new Vector3(49f, 0f, 9f), Vector3.up, Vector3.back).magnitude;
            float straight = new PlaneSlide(_settings).Touch(new Vector3(5f, 0f, 49f), Vector3.up, Vector3.back).magnitude;
            Assert.Greater(graze, straight + 10f);
        }

        [Test]
        public void TouchingAgain_ItGoesOnToTheSameSide() {
            PlaneSlide slide = new(_settings);
            slide.Touch(new Vector3(10f, 0f, 49f), Vector3.up, Vector3.back);
            slide.Touch(new Vector3(-3f, 0f, 49f), Vector3.up, Vector3.back);
            Assert.Greater(slide.Direction.x, 0.9f);
        }

        [Test]
        public void TheViewStraightAtTheSurface_DoesNotTurnIt_AndToTheSide_Does() {
            PlaneSlide slide = new(_settings);
            slide.Touch(new Vector3(10f, 0f, 49f), Vector3.up, Vector3.back);
            Vector3 before = slide.Direction;
            slide.Step(Vector3.forward, 0.02f);
            Assert.AreEqual(0f, Vector3.Angle(before, slide.Direction), 0.01f);

            slide.Step(Vector3.up, 0.02f);
            Assert.Greater(slide.Direction.y, before.y);
        }
    }
}
