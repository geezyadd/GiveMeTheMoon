using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.Tests {
    public sealed class EyeGlideTests {
        private readonly EyeGlide _glide = new();

        [Test]
        public void BeginsWhereTheEyeWasAndEndsOnTheNewPlace() {
            _glide.Begin(Vector3.zero, Vector3.forward * 10f, 0.3f, 5f);

            Assert.That(_glide.Place(Vector3.up, 5f), Is.EqualTo(Vector3.zero));
            Assert.That(_glide.Place(Vector3.up, 5.3f), Is.EqualTo(Vector3.up));
        }

        [Test]
        public void StoppedItLeavesTheEyeAlone() {
            _glide.Begin(Vector3.zero, Vector3.forward * 10f, 0.3f, 5f);
            _glide.Stop();

            Assert.That(_glide.Place(Vector3.up, 5.1f), Is.EqualTo(Vector3.up));
        }
    }
}
