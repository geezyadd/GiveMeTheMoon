using NUnit.Framework;

namespace Features.DioramaModule.Editor.Tests {
    public sealed class DioramaGlideTests {
        [Test]
        public void WhenTheTimeIsOver_ThenTheCameraIsInside() {
            DioramaGlide glide = new();
            glide.MoveIn(1f, 2f);
            Assert.AreEqual(0.5f, glide.Weight, 0.001f);
            glide.MoveIn(1f, 2f);
            Assert.AreEqual(1f, glide.Weight, 0.001f);
        }

        [Test]
        public void WhenItTurnsBackHalfWay_ThenItGoesOnFromThereAndEndsAtThePlayer() {
            DioramaGlide glide = new();
            glide.MoveIn(1f, 2f);
            glide.MoveBack(0.1f, 1f);
            Assert.That(glide.Weight, Is.InRange(0.3f, 0.5f));
            Assert.IsFalse(glide.IsBack);
            glide.MoveBack(1f, 1f);
            Assert.IsTrue(glide.IsBack);
        }
    }
}
