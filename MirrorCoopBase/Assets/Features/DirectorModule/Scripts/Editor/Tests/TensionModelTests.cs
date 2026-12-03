using Features.DirectorModule.Data;
using NUnit.Framework;

namespace Features.DirectorModule.Editor.Tests {
    public sealed class TensionModelTests {
        [Test]
        public void Add_ClampsBetweenZeroAndOne() {
            TensionModel model = new();

            model.Add(0.6f);
            model.Add(0.6f);
            Assert.That(model.Tension, Is.EqualTo(1f));

            model.Add(-3f);
            Assert.That(model.Tension, Is.EqualTo(0f));
        }

        [Test]
        public void SetLimits_ClampsAndLowersAFloorAboveTheCeiling() {
            TensionModel model = new();

            model.SetLimits(0.8f, 0.5f);
            Assert.That(model.Floor, Is.EqualTo(0.5f));
            Assert.That(model.Ceiling, Is.EqualTo(0.5f));

            model.SetLimits(-1f, 2f);
            Assert.That(model.Floor, Is.EqualTo(0f));
            Assert.That(model.Ceiling, Is.EqualTo(1f));
        }

        [Test]
        public void ResetLimits_OpensTheLimits() {
            TensionModel model = new();
            model.SetLimits(0.3f, 0.6f);

            model.ResetLimits();

            Assert.That(model.Floor, Is.EqualTo(0f));
            Assert.That(model.Ceiling, Is.EqualTo(1f));
        }

        [Test]
        public void Reset_ClearsTensionAndPhaseButKeepsLimits() {
            TensionModel model = new();
            model.SetLimits(0.3f, 0.6f);
            model.SetTension(0.5f);
            model.SetPhase(TensionPhase.Peak);

            model.Reset();

            Assert.That(model.Tension, Is.EqualTo(0f));
            Assert.That(model.Phase, Is.EqualTo(TensionPhase.Calm));
            Assert.That(model.Floor, Is.EqualTo(0.3f));
            Assert.That(model.Ceiling, Is.EqualTo(0.6f));
        }

        [Test]
        public void OnChanged_FiresOnlyOnARealChange() {
            TensionModel model = new();
            int changes = 0;
            model.OnChanged += () => changes++;

            model.SetTension(0.4f);
            model.SetTension(0.4f);
            model.SetPhase(TensionPhase.Calm);
            model.SetLimits(0f, 1f);

            Assert.That(changes, Is.EqualTo(1));
        }
    }
}
