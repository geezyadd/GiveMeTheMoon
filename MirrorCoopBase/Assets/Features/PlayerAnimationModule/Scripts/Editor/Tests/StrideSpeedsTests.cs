using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class StrideSpeedsTests {
        private static readonly StrideSpeeds SPEEDS = new() { Walk = 3f, Run = 5f, RunBackward = 5f, Sprint = 8f };

        [Test]
        public void WhenAClipIsFastEnough_ThenClipsPlayAtTheirOwnSpeed() {
            Assert.AreEqual(1f, SPEEDS.PlaybackSpeed(Vector2.zero));
            Assert.AreEqual(1f, SPEEDS.PlaybackSpeed(new Vector2(0f, 6f)));
            Assert.AreEqual(1f, SPEEDS.PlaybackSpeed(new Vector2(-8f, 0f)), 0.001f);
        }

        [Test]
        public void WhenFasterThanTheFastestClip_ThenClipsPlayFasterByAsMuch() {
            Assert.AreEqual(1.25f, SPEEDS.PlaybackSpeed(new Vector2(0f, 10f)), 0.001f);
            Assert.AreEqual(2f, SPEEDS.PlaybackSpeed(new Vector2(0f, -10f)), 0.001f);
        }
    }
}
