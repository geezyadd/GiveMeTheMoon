using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Features.RunLogModule.Editor.Tests {
    public sealed class LaunchLogArchiveTests {
        private static readonly DateTime FirstLaunch = new(2026, 12, 26, 22, 42, 32);

        private string _root;
        private string _folder;
        private string _log;

        [SetUp]
        public void SetUp() {
            _root = Path.Combine(Path.GetTempPath(), "LaunchLogArchiveTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_root);
            _folder = Path.Combine(_root, "LaunchLogs");
            _log = Path.Combine(_root, "Player-prev.log");
        }

        [TearDown]
        public void TearDown() =>
            Directory.Delete(_root, true);

        [Test]
        public void WhenThereIsNoLog_ThenNothingIsKept() {
            new LaunchLogArchive(_folder, 2).Keep(_log);

            Assert.IsFalse(Directory.Exists(_folder));
        }

        [Test]
        public void WhenTheSameLogIsKeptTwice_ThenThereIsOneCopyNamedByItsEnd() {
            LaunchLogArchive archive = new(_folder, 2);
            WriteLog("crashed", FirstLaunch);

            archive.Keep(_log);
            archive.Keep(_log);

            CollectionAssert.AreEqual(new[] { "launch_2026-12-26_22-42-32.log" }, KeptNames());
            Assert.AreEqual("crashed", File.ReadAllText(Directory.GetFiles(_folder).Single()));
        }

        [Test]
        public void WhenThereAreMoreThanToKeep_ThenOnlyTheOldestGo() {
            LaunchLogArchive archive = new(_folder, 2);
            for (int i = 0; i < 3; i++) {
                WriteLog("launch " + i, FirstLaunch.AddDays(i));
                archive.Keep(_log);
            }

            CollectionAssert.AreEqual(new[] { "launch_2026-12-27_22-42-32.log", "launch_2026-12-28_22-42-32.log" }, KeptNames());
        }

        private void WriteLog(string text, DateTime endedAt) {
            File.WriteAllText(_log, text);
            File.SetLastWriteTime(_log, endedAt);
        }

        private string[] KeptNames() =>
            Directory.GetFiles(_folder).Select(Path.GetFileName).OrderBy(name => name, StringComparer.Ordinal).ToArray();
    }
}
