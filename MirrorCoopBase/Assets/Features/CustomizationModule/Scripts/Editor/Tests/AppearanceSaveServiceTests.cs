using System.IO;
using Features.CustomizationModule.Scripts.Core;
using Features.CustomizationModule.Scripts.Saving;
using Features.SavingSystemModule;
using NUnit.Framework;
using UnityEngine;

namespace Features.CustomizationModule.Editor.Tests {
    // The pick goes through the real save service (a temporary folder instead of the Steam one) and comes back after
    // the files are read again, as on the next launch.
    public sealed class AppearanceSaveServiceTests {
        private const string PASSPHRASE = "test passphrase";
        private const string FOLDER_PREFIX = "AppearanceSaveServiceTests_";
        private const float TOLERANCE = 0.0001f;

        private string _folderPath;

        [SetUp]
        public void SetUp() =>
            _folderPath = Path.Combine(Path.GetTempPath(), FOLDER_PREFIX + System.Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown() {
            if (Directory.Exists(_folderPath))
                Directory.Delete(_folderPath, true);
        }

        [Test]
        public void WhenAPickIsSaved_ThenAFreshServiceLoadsItBack() {
            AppearanceColors pick = new(new Color(0.8f, 0.6f, 0.5f, 1f), new Color(0.1f, 0.4f, 0.9f, 1f));
            new AppearanceSaveService(CreateService()).Save(pick);

            SaveService reloaded = CreateService();
            reloaded.LoadFiles();
            bool isLoaded = new AppearanceSaveService(reloaded).TryLoad(out AppearanceColors loaded);

            Assert.That(isLoaded, Is.True);
            AssertClose(loaded.Skin, pick.Skin);
            AssertClose(loaded.Suit, pick.Suit);
        }

        [Test]
        public void WhenThereIsNoSave_ThenNothingIsLoaded() {
            SaveService service = CreateService();
            service.LoadFiles();

            bool isLoaded = new AppearanceSaveService(service).TryLoad(out AppearanceColors _);

            Assert.That(isLoaded, Is.False);
        }

        private SaveService CreateService() =>
            new(new SaveDataStore(), new SaveFileStorage(new FixedSaveFolderPath(_folderPath), new SaveFileCipher(PASSPHRASE)));

        private static void AssertClose(Color actual, Color expected) {
            Assert.That(actual.r, Is.EqualTo(expected.r).Within(TOLERANCE));
            Assert.That(actual.g, Is.EqualTo(expected.g).Within(TOLERANCE));
            Assert.That(actual.b, Is.EqualTo(expected.b).Within(TOLERANCE));
            Assert.That(actual.a, Is.EqualTo(1f));
        }
    }
}
