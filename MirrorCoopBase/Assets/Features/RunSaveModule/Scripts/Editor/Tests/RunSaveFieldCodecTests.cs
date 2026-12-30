using Features.DiveModule.Continuation;
using Features.DiveModule.FarRocks;
using NUnit.Framework;
using UnityEngine;

namespace Features.RunSaveModule.Editor.Tests {
    public sealed class RunSaveFieldCodecTests {
        private static readonly string[] CLASSES = { "Small", "Big" };

        [Test]
        public void WhenAFieldIsPacked_ThenItComesBackTheSame() {
            DiveSavedField back = RunSaveFieldCodec.Unpack(RunSaveFieldCodec.Pack(Field()), CLASSES, CLASSES);

            Assert.That(back.Islands, Is.EqualTo(new[] { new Vector3(1f, 2f, 3f) }));
            Assert.That(back.Rocks.Count, Is.EqualTo(2));
            Assert.That(back.Rocks[0].IsWhole, Is.True);
            Assert.That(back.Rocks[0].Rock.Position, Is.EqualTo(new Vector3(10f, 0f, -5f)));
            Assert.That(back.Rocks[1].Health, Is.EqualTo(42f));
            Assert.That(back.Rocks[1].Rock.Size, Is.EqualTo(7f));
            Assert.That(back.Rocks[1].Rock.SizeClassIndex, Is.EqualTo(1));
            Assert.That(back.Rocks[1].Rock.ShapeIndex, Is.EqualTo(3));
            Assert.That(back.Rocks[1].Rock.VeinVariant, Is.EqualTo(2));
        }

        [Test]
        public void WhenTheClassesHaveChanged_ThenRocksKeepTheirClassByNameAndAGoneOneIsLeftOut() {
            DiveSavedField back = RunSaveFieldCodec.Unpack(RunSaveFieldCodec.Pack(Field()), CLASSES, new[] { "New", "Other", "Big" });

            Assert.That(back.Rocks.Count, Is.EqualTo(1));
            Assert.That(back.Rocks[0].Rock.SizeClassIndex, Is.EqualTo(2));
        }

        private static DiveSavedField Field() {
            var field = new DiveSavedField();
            field.Islands.Add(new Vector3(1f, 2f, 3f));
            field.Rocks.Add(new DiveSavedRock(new DiveFarRock(new Vector3(10f, 0f, -5f), Quaternion.identity, 2f, 0, 1, 0)));
            field.Rocks.Add(new DiveSavedRock(new DiveFarRock(Vector3.up, Quaternion.Euler(10f, 20f, 30f), 7f, 1, 3, 2), 42f));
            return field;
        }
    }
}
