using Features.TelescopeModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TelescopeModule.Editor.Tests {
    // The first aim is taken at once, later ones are eased toward the short way round.
    public sealed class TelescopeAimSmoothingTests {
        [Test]
        public void TheFirstAimIsTakenAtOnceAndLaterOnesAreEasedTheShortWay() {
            TelescopeAimSmoothing smoothing = new(0.1f);
            smoothing.Advance(new Vector2(170f, 10f), 0.02f);
            Assert.AreEqual(170f, smoothing.Yaw);
            Assert.AreEqual(10f, smoothing.Pitch);

            smoothing.Advance(new Vector2(-170f, 20f), 0.02f);

            Assert.That(smoothing.Yaw, Is.GreaterThan(170f).And.LessThan(190f));
            Assert.That(smoothing.Pitch, Is.GreaterThan(10f).And.LessThan(20f));
        }
    }
}
