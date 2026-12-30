using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleMissMotionTests {
        private GrappleConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = ScriptableObject.CreateInstance<GrappleConfiguration>();

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void WhenTheRopeHasFlownOut_ThenItHangsAtItsWholeLength() {
            Assert.AreEqual(0f, GrappleMissMotion.Extent(_configuration, 0f), 0.0001f);
            Assert.AreEqual(1f, GrappleMissMotion.Extent(_configuration, _configuration.MissFlySeconds), 0.0001f);
            Assert.AreEqual(1f, GrappleMissMotion.Extent(_configuration,
                _configuration.MissFlySeconds + _configuration.MissHangSeconds), 0.0001f);
        }

        [Test]
        public void WhenTheMissIsOver_ThenTheRopeIsBack() =>
            Assert.AreEqual(0f, GrappleMissMotion.Extent(_configuration, GrappleMissMotion.Seconds(_configuration)), 0.0001f);
    }
}
