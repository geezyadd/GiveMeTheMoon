using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public class SomersaultChoiceTests {
        private const float MAX_DEGREES = 75f;

        // A second long, one turn forward.
        private static ClipPart[] Clips() {
            var turns = new Quaternion[21];
            for (int i = 0; i < turns.Length; i++)
                turns[i] = Quaternion.Euler(360f * i / 20f, 0f, 0f);
            return new[] { new ClipPart { StartSeconds = 0f, EndSeconds = 1f, MaxSpeed = 1f, Turns = turns } };
        }

        private static SomersaultChoice ChooseClip(float seconds, Quaternion bodyTurn) {
            for (int seed = 0; seed < 100; seed++) {
                var choice = new SomersaultChoice();
                choice.Choose(seed, Clips(), seconds, bodyTurn, MAX_DEGREES);
                if (choice.Shown == 1)
                    return choice;
            }

            return null;
        }

        [Test]
        public void WhenThereIsTooLittleTime_ThenTheClipIsNotShown() =>
            Assert.IsNull(ChooseClip(0.8f, Quaternion.identity));

        [Test]
        public void WhenThereIsTime_ThenTheClipGoesFromItsStartToTheTouchdown() {
            SomersaultChoice choice = ChooseClip(1.28f, Quaternion.identity);

            Assert.IsNotNull(choice);
            Assert.AreEqual(0f, choice.ClipShare(0f), 0.01f);
            Assert.AreEqual(0.4f, choice.ClipShare(0.5f), 0.01f);
            Assert.AreEqual(1f, choice.ClipShare(1.28f), 0.01f);
        }

        [Test]
        public void WhenTheBodyFliesHeadFirst_ThenTheClipStartsWhereItIsHeadFirst() {
            SomersaultChoice choice = ChooseClip(0.8f, Quaternion.Euler(90f, 0f, 0f));

            Assert.IsNotNull(choice);
            Assert.AreEqual(0.25f, choice.ClipShare(0f), 0.01f);
        }

        [Test]
        public void WhenTheBodyIsTurnedAnotherWay_ThenTheClipIsNotShown() =>
            Assert.IsNull(ChooseClip(1.28f, Quaternion.Euler(-120f, 0f, 0f)));
    }
}
