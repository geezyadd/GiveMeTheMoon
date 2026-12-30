using Features.RunSaveModule.Data;
using NUnit.Framework;

namespace Features.RunSaveModule.Editor.Tests {
    public sealed class RunSaveSlotsTests {
        private RunSaveSlots _slots;

        [SetUp]
        public void SetUp() =>
            _slots = new RunSaveSlots(new MemorySaves());

        [Test]
        public void WhenNothingIsWritten_ThenTheSlotIsEmpty() {
            Assert.That(_slots.TryGetSummary(0, out _), Is.False);
        }

        [Test]
        public void WhenARunIsWritten_ThenItsDataComesBack() {
            var data = new RunSaveData { Balance = 120, Field = new byte[] { 1, 2, 3 } };
            data.Players.Add(new RunSavePlayer { Key = "steam:1", Levels = { ["drill"] = 3 }, HandWeapons = { "laser" } });
            _slots.Write(1, data, new RunSaveSummary { Balance = 120 });

            Assert.That(_slots.TryLoad(1, out RunSaveData loaded), Is.True);
            Assert.That(loaded.Balance, Is.EqualTo(120));
            Assert.That(loaded.Field, Is.EqualTo(data.Field));
            Assert.That(loaded.Players[0].Levels["drill"], Is.EqualTo(3));
            Assert.That(loaded.Players[0].HandWeapons, Is.EqualTo(new[] { "laser" }));
            Assert.That(_slots.TryLoad(0, out _), Is.False, "another slot stays empty");
        }

        [Test]
        public void WhenARunIsWrittenAgain_ThenTheSlotHoldsTheLastOne() {
            Write(60f);
            Write(120f);

            Assert.That(_slots.TryGetSummary(0, out RunSaveSummary summary), Is.True);
            Assert.That(summary.PlayedSeconds, Is.EqualTo(120f));
        }

        private void Write(float played) =>
            _slots.Write(0, new RunSaveData { PlayedSeconds = played }, new RunSaveSummary { PlayedSeconds = played });
    }
}
