using Features.CameraModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.CameraModule.Editor.Tests {
    public sealed class LookInputTests {
        [Test]
        public void EventsOfOneFrame_CountTheMovementOnce() {
            var look = new LookInput();
            look.Add(new Vector2(10f, 1f), 5);
            look.Add(new Vector2(20f, 3f), 5);
            look.Add(new Vector2(30f, 4f), 5);

            Assert.AreEqual(new Vector2(30f, 4f), look.Take());
        }

        [Test]
        public void FramesNotTakenYet_AddUp() {
            var look = new LookInput();
            look.Add(new Vector2(10f, 0f), 5);
            look.Add(new Vector2(10f, 0f), 6);
            look.Add(new Vector2(15f, 0f), 6);

            Assert.AreEqual(new Vector2(25f, 0f), look.Take());
            Assert.AreEqual(Vector2.zero, look.Take());
        }

        [Test]
        public void DroppedMovement_DoesNotComeBackWithTheFramesNextEvent() {
            var look = new LookInput();
            look.Add(new Vector2(10f, 0f), 5);
            look.Drop();
            look.Add(new Vector2(12f, 0f), 5);

            Assert.AreEqual(new Vector2(2f, 0f), look.Take());
        }
    }
}
