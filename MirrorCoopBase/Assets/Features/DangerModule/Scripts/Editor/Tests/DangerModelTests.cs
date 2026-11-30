using Features.DangerModule.Data;
using NUnit.Framework;

namespace Features.DangerModule.Editor.Tests {
    // Danger starts at zero, stays within 0..1 and tells a change once.
    public sealed class DangerModelTests {
        [Test]
        public void DangerStartsAtZeroAndStaysWithinItsRange() {
            DangerModel model = new();
            Assert.AreEqual(0f, model.Danger);

            model.SetDanger(3f);
            Assert.AreEqual(1f, model.Danger);

            model.SetDanger(-1f);
            Assert.AreEqual(0f, model.Danger);
        }

        [Test]
        public void OnlyAChangeIsTold() {
            DangerModel model = new();
            int changes = 0;
            model.OnChanged += () => changes++;

            model.SetDanger(0f);
            model.SetDanger(0.5f);
            model.SetDanger(0.5f);

            Assert.AreEqual(1, changes);
        }
    }
}
