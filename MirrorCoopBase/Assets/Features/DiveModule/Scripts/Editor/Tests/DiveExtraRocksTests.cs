using Features.DiveModule.Debugging;
using Features.DiveModule.FarRocks;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveExtraRocksTests {
        [Test]
        public void WhenARockIsNear_ThenThePlaceIsTaken_AlsoFromTheNextCell() {
            var places = new DiveExtraRockPlaces(widestRock: 10f, gap: 1f);
            places.Take(new Vector3(10.5f, 0f, 0f), 10f);

            Assert.That(places.IsFree(new Vector3(20f, 0f, 0f), 10f), Is.False);
            Assert.That(places.IsFree(new Vector3(-0.2f, 0f, 0f), 9f), Is.True);
            Assert.That(places.IsFree(new Vector3(22f, 0f, 0f), 10f), Is.True);
        }

        [Test]
        public void WhenTheFieldIsCleared_ThenTheExtraRocksAreForgotten() {
            var farRocks = new DiveFarRockModel();
            var extraRocks = new DiveExtraRocksModel(farRocks);
            extraRocks.Add(2.5f);
            Assert.That(extraRocks.Add(2.5f), Is.False);

            farRocks.Clear();

            Assert.That(extraRocks.HasAny, Is.False);
        }

        [Test]
        public void ASavedField_HasNoExtraRocks() {
            var farRocks = new DiveFarRockModel();
            var extraRocks = new DiveExtraRocksModel(farRocks);
            farRocks.Add(new DiveFarRock(Vector3.zero, Quaternion.identity, 3f, 0, 0, 0));
            farRocks.Add(new DiveFarRock(Vector3.one * 50f, Quaternion.identity, 2.5f, 0, 0, 0));
            extraRocks.Add(2.5f);

            var field = new Continuation.DiveFieldCapture(farRocks, new DiveRockRegistry(), extraRocks)
                .Capture(System.Array.Empty<Vector3>());

            Assert.That(field.Rocks, Has.Count.EqualTo(1));
            Assert.That(field.Rocks[0].Rock.Size, Is.EqualTo(3f));
        }
    }
}
