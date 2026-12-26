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
    }
}
