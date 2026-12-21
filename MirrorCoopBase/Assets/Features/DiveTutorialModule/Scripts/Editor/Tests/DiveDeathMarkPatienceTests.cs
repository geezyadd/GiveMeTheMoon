using Features.DiveTutorialModule.Death;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveTutorialModule.Editor.Tests {
    public sealed class DiveDeathMarkPatienceTests {
        private const float HEADING_DEGREES = 40f;

        private static readonly Vector3 TO_PLACE = Vector3.forward * 80f;

        private DiveDeathMarkPatience _patience;

        [SetUp]
        public void SetUp() {
            _patience = new DiveDeathMarkPatience();
            _patience.Step(TO_PLACE, Vector3.zero, HEADING_DEGREES, 10f);
        }

        [Test]
        public void WhenThePlayerStands_ThenTheTimeRuns() =>
            Assert.AreEqual(10f, _patience.IdleSeconds);

        [Test]
        public void WhenThePlayerFliesElsewhere_ThenTheTimeRunsOn() {
            _patience.Step(TO_PLACE, Vector3.right * 10f, HEADING_DEGREES, 5f);

            Assert.AreEqual(15f, _patience.IdleSeconds);
        }

        [Test]
        public void WhenThePlayerFliesThere_ThenTheTimeStartsOver() {
            _patience.Step(TO_PLACE, new Vector3(3f, 0f, 10f), HEADING_DEGREES, 5f);

            Assert.AreEqual(0f, _patience.IdleSeconds);
        }

        [Test]
        public void WhenTheBodyOnlyDriftsThatWay_ThenTheTimeRunsOn() {
            _patience.Step(TO_PLACE, Vector3.forward * 0.6f, HEADING_DEGREES, 5f);

            Assert.AreEqual(15f, _patience.IdleSeconds);
        }
    }
}
