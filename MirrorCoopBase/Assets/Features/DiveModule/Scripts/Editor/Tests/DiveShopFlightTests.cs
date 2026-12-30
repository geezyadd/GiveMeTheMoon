using Features.DiveModule.ShopArrival;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveShopFlightTests {
        private const float STEP = 1f / 60f;

        private static readonly Pose Place = new(new Vector3(1f, 0f, 2.5f), Quaternion.Euler(0f, 90f, 0f));

        private static readonly DiveShopFlightShape Shape = new() {
            Start = new Vector3(-158f, 89f, 124f), StartBend = new Vector3(-53f, 41f, 56f), FinalStraight = 25f,
            FinalHeight = 8f, Seconds = 6.5f, BrakeSeconds = 4.5f, BrakeLate = 1.4f, SwaysPerSecond = 0.4f,
            SwayDamping = 0.5f, NodPerBrake = 0.3f, NodMost = 4f, SinkShare = 0.3f, SinkMost = 0.3f, Bank = 25f,
            SettleSeconds = 3f
        };

        private readonly DiveShopFlight _flight = new(Shape, Place);

        [Test]
        public void Flight_StartsFarAway_AndEndsExactlyInItsPlace() {
            Assert.That(Vector3.Distance(_flight.At(0f).position, Place.position + Shape.Start), Is.LessThan(0.5f));

            Pose end = _flight.At(_flight.Seconds);
            Assert.That(Vector3.Distance(end.position, Place.position), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(end.rotation, Place.rotation), Is.LessThan(0.01f));
        }

        [Test]
        public void Flight_HasNoJerks() {
            Vector3 lastMove = _flight.At(STEP).position - _flight.At(0f).position;
            Quaternion lastRotation = _flight.At(STEP).rotation;
            for (float seconds = 2f * STEP; seconds <= _flight.Seconds; seconds += STEP) {
                Vector3 move = _flight.At(seconds).position - _flight.At(seconds - STEP).position;
                Quaternion rotation = _flight.At(seconds).rotation;
                Assert.That((move - lastMove).magnitude, Is.LessThan(0.03f), $"speed at {seconds}");
                Assert.That(Quaternion.Angle(rotation, lastRotation), Is.LessThan(1f), $"turn at {seconds}");
                lastMove = move;
                lastRotation = rotation;
            }
        }

        [Test]
        public void Nose_GoesDownFromTheBraking_AndSwingsALittlePast() {
            float down = 0f;
            float up = 0f;
            for (float seconds = 0f; seconds <= _flight.Seconds; seconds += STEP) {
                float nose = Mathf.Asin((_flight.At(seconds).rotation * Vector3.forward).y) * Mathf.Rad2Deg;
                down = Mathf.Min(down, nose);
                up = Mathf.Max(up, nose);
            }

            Assert.That(down, Is.InRange(-Shape.NodMost * 1.3f, -2f));
            Assert.That(up, Is.InRange(0.05f, 1.5f));
        }

        [Test]
        public void Van_NeverSinksDeeperThanItsCushion() {
            for (float seconds = 0f; seconds <= _flight.Seconds; seconds += STEP)
                Assert.That(_flight.At(seconds).position.y, Is.GreaterThan(Place.position.y - Shape.SinkMost));
        }

        [Test]
        public void Way_GoesThroughItsStartAndPlace() {
            Assert.That(_flight.DistanceToWay(Place.position), Is.LessThan(0.01f));
            Assert.That(_flight.DistanceToWay(Place.position + Shape.Start), Is.LessThan(0.01f));
            Assert.That(_flight.DistanceToWay(Place.position + Vector3.down * 20f), Is.EqualTo(20f).Within(0.1f));
        }
    }
}
