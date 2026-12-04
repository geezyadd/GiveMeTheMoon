using Features.TraderModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TraderModule.Editor.Tests {
    public sealed class TraderLeftBehindRuleTests {
        private const float DISTANCE = 300f;

        private readonly TraderLeftBehindRule _rule = new();

        [Test]
        public void WhenTheIslandIsFarAhead_ThenItIsNotLeftBehind() =>
            Assert.That(_rule.IsLeftBehind(new Vector3(0f, -14f, 350f), Vector3.zero, Vector3.forward, DISTANCE), Is.False);

        [Test]
        public void WhenTheIslandIsBehindButClose_ThenItIsNotLeftBehind() =>
            Assert.That(_rule.IsLeftBehind(new Vector3(0f, -14f, -250f), Vector3.zero, Vector3.forward, DISTANCE), Is.False);

        [Test]
        public void WhenTheIslandIsBehindAndFar_ThenItIsLeftBehind() =>
            Assert.That(_rule.IsLeftBehind(new Vector3(0f, -14f, -310f), Vector3.zero, Vector3.forward, DISTANCE), Is.True);

        [Test]
        public void WhenTheShipTurnedAwayFromTheIsland_ThenAFarIslandIsLeftBehind() =>
            Assert.That(_rule.IsLeftBehind(new Vector3(0f, -14f, 350f), Vector3.zero, Vector3.back, DISTANCE), Is.True);

        [Test]
        public void WhenOnlyTheHeightIsFar_ThenTheIslandIsNotLeftBehind() =>
            Assert.That(_rule.IsLeftBehind(new Vector3(0f, -400f, -10f), Vector3.zero, Vector3.forward, DISTANCE), Is.False);
    }
}
