using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.UpgradeModule.Editor.Tests {
    public sealed class UpgradeProgressTests {
        private UpgradeDefinition _drill;
        private UpgradeDefinition _rope;
        private UpgradeDefinition _drones;
        private UpgradeCatalog _catalog;

        [SetUp]
        public void SetUp() {
            _drill = CreateUpgrade("drill", 4, false);
            _rope = CreateUpgrade("rope", 2, false);
            _drones = CreateUpgrade("drones", 6, true);
            _catalog = ScriptableObject.CreateInstance<UpgradeCatalog>();
            SerializedObject catalog = new(_catalog);
            SetReferences(catalog.FindProperty("_upgrades"), _drill, _rope, _drones);
            catalog.ApplyModifiedPropertiesWithoutUndo();
        }

        [Test]
        public void WhenNothingIsBought_ThenTheShareIsZero() =>
            Assert.AreEqual(0f, ShareOf(new LevelsStub()));

        [Test]
        public void WhenOwnLevelsAreBought_ThenTheyCountOutOfAllOwnLevels() =>
            Assert.AreEqual(0.5f, ShareOf(new LevelsStub { ["drill"] = 1, ["rope"] = 1 }), 0.001f);

        [Test]
        public void WhenTheCrewBuysTogether_ThenItDoesNotCount() =>
            Assert.AreEqual(0f, ShareOf(new LevelsStub { ["drones"] = 5 }));

        [Test]
        public void WhenAnUpgradeIsLeftOut_ThenTheRestIsTheWhole() =>
            Assert.AreEqual(1f, ShareOf(new LevelsStub { ["drill"] = 3 }, _rope));

        private float ShareOf(IUpgradeLevels levels, params UpgradeDefinition[] notCounted) =>
            UpgradeProgress.ShareOf(levels, _catalog, notCounted);

        // The first level is what everybody starts with.
        private static UpgradeDefinition CreateUpgrade(string id, int levels, bool isCrewWide) {
            UpgradeDefinition upgrade = ScriptableObject.CreateInstance<UpgradeDefinition>();
            SerializedObject serialized = new(upgrade);
            serialized.FindProperty("_id").stringValue = id;
            serialized.FindProperty("_levels").arraySize = levels;
            serialized.FindProperty("_crewWide").boolValue = isCrewWide;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return upgrade;
        }

        private static void SetReferences(SerializedProperty list, params UnityEngine.Object[] values) {
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private sealed class LevelsStub : Dictionary<string, int>, IUpgradeLevels {
            public bool IsRunOn => true;
            public int HandWeaponsBought => default;

            public int LevelOf(UpgradeDefinition upgrade) =>
                TryGetValue(upgrade.Id, out int level) ? level : 0;

            public float ValueOf(UpgradeDefinition upgrade) =>
                throw new NotSupportedException();

            public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next) =>
                throw new NotSupportedException();
        }
    }
}
