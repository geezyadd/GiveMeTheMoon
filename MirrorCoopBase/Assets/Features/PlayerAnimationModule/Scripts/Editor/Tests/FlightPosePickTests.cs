using System.Collections.Generic;
using NUnit.Framework;

namespace Features.PlayerAnimationModule.Editor.Tests {
    public sealed class FlightPosePickTests {
        [Test]
        public void Next_NoPoses_PicksNone() =>
            Assert.That(FlightPosePick.Next(5, 0, FlightPosePick.NONE), Is.EqualTo(FlightPosePick.NONE));

        [Test]
        public void Next_OnePose_IsShownAgain() =>
            Assert.That(FlightPosePick.Next(5, 1, 0), Is.EqualTo(0));

        [Test]
        public void Next_SameSeedAndLast_SamePick() =>
            Assert.That(FlightPosePick.Next(1234, 7, 3), Is.EqualTo(FlightPosePick.Next(1234, 7, 3)));

        [Test]
        public void IsShown_ManyFlights_AboutTheChanceOfThem() {
            const int flights = 2000;
            int shown = 0;
            for (int flight = 0; flight < flights; flight++)
                shown += FlightPosePick.IsShown((flight * 1.37d).GetHashCode(), 0.6f) ? 1 : 0;

            Assert.That(shown / (float)flights, Is.EqualTo(0.6f).Within(0.05f));
        }

        [Test]
        public void IsShown_NoChanceNeverAndFullAlways() {
            for (int flight = 0; flight < 200; flight++) {
                int seed = (flight * 1.37d).GetHashCode();
                Assert.That(FlightPosePick.IsShown(seed, 0f), Is.False);
                Assert.That(FlightPosePick.IsShown(seed, 1f), Is.True);
            }
        }

        [Test]
        public void Next_ManyFlights_ShowsEveryPoseAndNeverTwiceInARow() {
            const int count = 7;
            var shown = new HashSet<int>();
            int last = FlightPosePick.NONE;
            for (int flight = 0; flight < 200; flight++) {
                int pick = FlightPosePick.Next((flight * 1.37d).GetHashCode(), count, last);
                Assert.That(pick, Is.InRange(0, count - 1));
                Assert.That(pick, Is.Not.EqualTo(last));
                shown.Add(pick);
                last = pick;
            }

            Assert.That(shown.Count, Is.EqualTo(count));
        }
    }
}
