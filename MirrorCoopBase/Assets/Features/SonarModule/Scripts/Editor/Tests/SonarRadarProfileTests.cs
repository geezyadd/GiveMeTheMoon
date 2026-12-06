using Features.SonarModule.Contracts;
using Features.SonarModule.Scripts.Configurations;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.SonarModule.Editor.Tests {
    // What each radar tier finds: the plain radar everything but threats, the rusty sonar only landmarks, the tactical
    // radar threats as well.
    public sealed class SonarRadarProfileTests {
        private SonarContactKind _rock;
        private SonarContactKind _station;
        private SonarContactKind _meteor;

        [SetUp]
        public void SetUp() {
            _rock = CreateKind(false, false);
            _station = CreateKind(true, false);
            _meteor = CreateKind(false, true);
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(_rock);
            Object.DestroyImmediate(_station);
            Object.DestroyImmediate(_meteor);
        }

        [Test]
        public void PlainRadar_ShowsRocksAndLandmarks_NotThreats() {
            SonarRadarProfile profile = new();

            Assert.IsTrue(profile.Shows(_rock));
            Assert.IsTrue(profile.Shows(_station));
            Assert.IsFalse(profile.Shows(_meteor));
        }

        [Test]
        public void RustySonar_ShowsOnlyLandmarks() {
            SonarRadarProfile profile = CreateProfile(true, false);

            Assert.IsFalse(profile.Shows(_rock));
            Assert.IsTrue(profile.Shows(_station));
            Assert.IsFalse(profile.Shows(_meteor));
        }

        [Test]
        public void TacticalRadar_ShowsThreatsToo() {
            SonarRadarProfile profile = CreateProfile(false, true);

            Assert.IsTrue(profile.Shows(_rock));
            Assert.IsTrue(profile.Shows(_station));
            Assert.IsTrue(profile.Shows(_meteor));
        }

        private static SonarContactKind CreateKind(bool isLandmark, bool isMovingThreat) {
            SonarContactKind kind = ScriptableObject.CreateInstance<SonarContactKind>();
            SerializedObject serialized = new(kind);
            serialized.FindProperty("_isLandmark").boolValue = isLandmark;
            serialized.FindProperty("_isMovingThreat").boolValue = isMovingThreat;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return kind;
        }

        // A profile is a plain serialized class: set through a holder asset, as the configuration does.
        private static SonarRadarProfile CreateProfile(bool isLandmarksOnly, bool showsThreats) {
            SonarConfiguration configuration = ScriptableObject.CreateInstance<SonarConfiguration>();
            SerializedObject serialized = new(configuration);
            SerializedProperty profile = serialized.FindProperty("_defaultProfile");
            profile.FindPropertyRelative("_isLandmarksOnly").boolValue = isLandmarksOnly;
            profile.FindPropertyRelative("_showsThreats").boolValue = showsThreats;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            SonarRadarProfile result = configuration.DefaultProfile;
            Object.DestroyImmediate(configuration);
            return result;
        }
    }
}
