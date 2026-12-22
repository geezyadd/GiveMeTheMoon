using System;
using System.Collections.Generic;
using Features.UpgradeModule.Generated;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.UpgradeModule.Editor.Tests {
    public sealed class UpgradeLevelsTests {
        private UpgradeDefinition _drill;
        private UpgradeDefinition _rope;
        private UpgradeCatalog _catalog;
        private ModelStub _model;
        private CrewStub _crew;
        private UpgradeRunModel _run;
        private UpgradeLevels _service;

        [SetUp]
        public void SetUp() {
            _drill = CreateUpgrade("drill", (0, 1f), (10, 1.4f), (60, 2f));
            _rope = CreateUpgrade("rope", (0, 1f), (30, 1.5f));
            _catalog = ScriptableObject.CreateInstance<UpgradeCatalog>();
            SerializedObject catalog = new(_catalog);
            SerializedProperty upgrades = catalog.FindProperty("_upgrades");
            upgrades.arraySize = 2;
            upgrades.GetArrayElementAtIndex(0).objectReferenceValue = _drill;
            upgrades.GetArrayElementAtIndex(1).objectReferenceValue = _rope;
            catalog.ApplyModifiedPropertiesWithoutUndo();
            _model = new ModelStub();
            _run = new UpgradeRunModel();
            _run.Begin();
            _crew = new CrewStub { RunNumber = _run.Run };
            _service = new UpgradeLevels(_model, _crew, _catalog, _run);
        }

        [TearDown]
        public void TearDown() {
            UnityEngine.Object.DestroyImmediate(_drill);
            UnityEngine.Object.DestroyImmediate(_rope);
            UnityEngine.Object.DestroyImmediate(_catalog);
        }

        [Test]
        public void WhenNoRunIsOn_ThenEveryUpgradeIsAtItsFirstLevel() {
            _model.Stored.AddRange(new[] { 1, 1 });
            _run.End();
            Assert.AreEqual(0, _service.LevelOf(_rope));
            Assert.AreEqual(1f, _service.ValueOf(_rope));
        }

        [Test]
        public void WhenALevelWasBought_ThenOnlyThatUpgradeIsWorthMore() {
            _model.Stored.AddRange(new[] { 1, 0 });
            Assert.AreEqual(1.4f, _service.ValueOf(_drill));
            Assert.AreEqual(1f, _service.ValueOf(_rope));
        }

        [Test]
        public void WhenThereIsANextLevel_ThenItIsTheOneRightAfter() {
            _model.Stored.AddRange(new[] { 1, 0 });
            Assert.IsTrue(_service.TryGetNext(_drill, out UpgradeLevel next));
            Assert.AreEqual(60, next.Price);
            Assert.AreEqual(2f, next.Value);
        }

        [Test]
        public void WhenTheTopLevelIsBought_ThenThereIsNoNext() {
            _model.Stored.AddRange(new[] { 0, 1 });
            Assert.IsFalse(_service.TryGetNext(_rope, out _));
        }

        [Test]
        public void WhenAValueIsSetByHand_ThenItGoesBeforeTheBoughtOneAndTheOthersStay() {
            _model.Stored.AddRange(new[] { 1, 1 });
            _model.Debug.AddRange(new[] { 7f, -1f });
            Assert.AreEqual(7f, _service.ValueOf(_drill));
            Assert.AreEqual(1.5f, _service.ValueOf(_rope));
            Assert.AreEqual(1, _service.LevelOf(_drill));
        }

        [Test]
        public void WhenAnUpgradeIsTheCrews_ThenTheCrewsLevelCountsNotThePlayers() {
            MakeCrewWide(_rope);
            _model.Stored.AddRange(new[] { 0, 0 });
            _crew.Stored.AddRange(new[] { 0, 1 });
            Assert.AreEqual(1, _service.LevelOf(_rope));
            Assert.AreEqual(1.5f, _service.ValueOf(_rope));
            Assert.IsFalse(_service.TryGetNext(_rope, out _));
        }

        [Test]
        public void WhenTheCrewsRecordIsOfAnEarlierRun_ThenNothingIsBought() {
            MakeCrewWide(_rope);
            _crew.Stored.AddRange(new[] { 0, 1 });
            _crew.RunNumber = _run.Run - 1;
            Assert.AreEqual(0, _service.LevelOf(_rope));
        }

        private static void MakeCrewWide(UpgradeDefinition upgrade) {
            SerializedObject serialized = new(upgrade);
            serialized.FindProperty("_crewWide").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static UpgradeDefinition CreateUpgrade(string id, params (long price, float value)[] levels) {
            UpgradeDefinition upgrade = ScriptableObject.CreateInstance<UpgradeDefinition>();
            SerializedObject serialized = new(upgrade);
            serialized.FindProperty("_id").stringValue = id;
            SerializedProperty list = serialized.FindProperty("_levels");
            list.arraySize = levels.Length;
            for (int i = 0; i < levels.Length; i++) {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("_price").longValue = levels[i].price;
                list.GetArrayElementAtIndex(i).FindPropertyRelative("_value").floatValue = levels[i].value;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return upgrade;
        }

#pragma warning disable 67
        private sealed class ModelStub : IReadOnlyPlayerUpgradesModel {
            public readonly List<int> Stored = new();
            public IReadOnlyList<int> Levels => Stored;
            public readonly List<float> Debug = new();
            public IReadOnlyList<float> DebugValues => Debug;
            public int HandWeaponsBought => 0;
            public int Run => 1;
            public bool IsAvailable => true;
            public event Action OnHandWeaponsBoughtChanged;
            public event Action OnRunChanged;
            public event Action<int, int> OnLevelsAdded;
            public event Action<int, int> OnLevelsRemoved;
            public event Action<int, int> OnLevelsSet;
            public event Action OnLevelsCleared;
            public event Action OnLevelsChanged;
            public event Action<int, float> OnDebugValuesAdded;
            public event Action<int, float> OnDebugValuesRemoved;
            public event Action<int, float> OnDebugValuesSet;
            public event Action OnDebugValuesCleared;
            public event Action OnDebugValuesChanged;
            public event Action OnChanged;
            public event Action OnAvailableChanged;
        }
        private sealed class CrewStub : IReadOnlyCrewUpgradesModel {
            public readonly List<int> Stored = new();
            public int RunNumber;
            public IReadOnlyList<int> Levels => Stored;
            public int Run => RunNumber;
            public bool IsAvailable => true;
            public event Action<int, int> OnLevelsAdded;
            public event Action<int, int> OnLevelsRemoved;
            public event Action<int, int> OnLevelsSet;
            public event Action OnLevelsCleared;
            public event Action OnLevelsChanged;
            public event Action OnRunChanged;
            public event Action OnChanged;
            public event Action OnAvailableChanged;
        }
#pragma warning restore 67
    }
}
