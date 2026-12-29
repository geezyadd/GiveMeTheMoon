using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using Features.DiveModule.Veins;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // A piece of a broken rock has no veins, near and far, and its own health.
    public sealed class DiveRockWithoutVeinsTests {
        private const string FIELD = "Assets/Features/DiveModule/GameResources/Configurations/DiveAsteroidFieldConfiguration_Default.asset";

        private DiveAsteroidFieldConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = AssetDatabase.LoadAssetAtPath<DiveAsteroidFieldConfiguration>(FIELD);

        [Test]
        public void WhenARockIsAPiece_ThenItsPrefabGivesItNoVeins() {
            var spots = new List<Vector3>();
            int prefabs = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Features/DiveModule/GameResources/Prefabs" })) {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab.TryGetComponent(out DiveRockVeins veins) == false)
                    continue;

                prefabs++;
                DiveAsteroidSizeClass withVeins = ClassWithVeins();
                veins.PickSpots(withVeins, 0, spots);
                Assert.That(spots.Count, Is.EqualTo(withVeins.VeinCount), prefab.name);
                veins.PickSpots(withVeins, DiveAsteroidPlacement.NO_VEINS, spots);
                Assert.That(spots, Is.Empty, prefab.name);
            }

            Assert.That(prefabs, Is.GreaterThan(0));
        }

        [Test]
        public void WhenAPieceBecomesAFarRock_ThenItStaysWithoutVeins() =>
            Assert.That(new DiveFarRock(Vector3.zero, Quaternion.identity, 1f, 0, 0, DiveAsteroidPlacement.NO_VEINS).VeinVariant,
                Is.EqualTo(DiveAsteroidPlacement.NO_VEINS));

        [Test]
        public void WhenAPieceHasItsOwnHealth_ThenOnlyThePieceHasIt() {
            DiveAsteroidSizeClass sizeClass = ClassWithVeins();
            Assert.That(sizeClass.HealthWithoutVeins, Is.GreaterThan(0f));
            Assert.That(DiveAsteroidHealthRule.MaxHealth(sizeClass, 1f, 30f, true), Is.EqualTo(sizeClass.HealthWithoutVeins));
            Assert.That(DiveAsteroidHealthRule.MaxHealth(sizeClass, 1f, 30f, false), Is.EqualTo(sizeClass.Health));
        }

        private DiveAsteroidSizeClass ClassWithVeins() {
            foreach (DiveAsteroidSizeClass sizeClass in _configuration.SizeClasses)
                if (sizeClass.VeinCount > 0)
                    return sizeClass;

            Assert.Fail("no size class has veins");
            return default;
        }
    }
}
