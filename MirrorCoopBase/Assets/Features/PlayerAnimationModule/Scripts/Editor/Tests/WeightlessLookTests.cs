using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class WeightlessLookTests {
        [Test]
        public void WhenTheBodyIsUpright_ThenTheHeadTurnsAsOnFoot() {
            Vector2 look = WeightlessLook.From(Quaternion.Euler(0f, 90f, 0f), 120f, 20f);
            Assert.AreEqual(20f, look.x, 0.1f);
            Assert.AreEqual(30f, look.y, 0.1f);
        }

        [Test]
        public void WhenTheBodyFliesHeadFirstWhereThePlayerLooks_ThenTheHeadTipsBack() {
            Vector2 look = WeightlessLook.From(Quaternion.Euler(90f, 0f, 0f), 0f, 0f);
            Assert.AreEqual(-90f, look.x, 0.1f);
            Assert.AreEqual(0f, look.y, 0.1f);
        }

        [Test]
        public void WhenTheLookPassesStraightBehind_ThenTheHeadDoesNotWhipOver() {
            float before = WeightlessLook.From(Quaternion.identity, 179f, 0f).y;
            float after = WeightlessLook.From(Quaternion.identity, 181f, 0f).y;
            Assert.Less(Mathf.Abs(before - after), 10f);
        }
    }
}
