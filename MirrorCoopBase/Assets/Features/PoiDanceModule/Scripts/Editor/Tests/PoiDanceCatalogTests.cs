using System;
using System.Collections.Generic;
using Features.EmoteModule.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.PoiDanceModule.Editor.Tests {
    // The dance list against the emote catalog: found by trigger name, not by place; and every startup check.
    public sealed class PoiDanceCatalogTests {
        private readonly List<Object> _created = new();
        private EmoteCatalog _catalog;

        [SetUp]
        public void SetUp() {
            _catalog = ScriptableObject.CreateInstance<EmoteCatalog>();
            _created.Add(_catalog);
            _catalog.SetEmotes(new[] {
                Entry("Wave", false), Entry("D1", true), Entry("D2", true), Entry("D3", true), Entry("D4", true), Entry("D5", true)
            });
        }

        [TearDown]
        public void TearDown() {
            foreach (Object created in _created)
                Object.DestroyImmediate(created);

            _created.Clear();
        }

        [Test]
        public void DancesAreFoundByTheirTriggerNotTheirPlace() =>
            CollectionAssert.AreEqual(new[] { 3, 1, 5, 2 }, PoiDanceCatalog.Resolve(new[] { "D3", "D1", "D5", "D2" }, _catalog));

        [Test]
        public void FewerThanFourDancesFail() =>
            Assert.Throws<InvalidOperationException>(() => PoiDanceCatalog.Resolve(new[] { "D1", "D2", "D3" }, _catalog));

        [Test]
        public void ADanceTheCatalogDoesNotHaveFails() =>
            Assert.Throws<InvalidOperationException>(() => PoiDanceCatalog.Resolve(new[] { "D1", "D2", "D3", "Nope" }, _catalog));

        [Test]
        public void ARepeatedDanceFails() =>
            Assert.Throws<InvalidOperationException>(() => PoiDanceCatalog.Resolve(new[] { "D1", "D2", "D3", "D1" }, _catalog));

        [Test]
        public void ADanceThatDoesNotLoopFails() =>
            Assert.Throws<InvalidOperationException>(() => PoiDanceCatalog.Resolve(new[] { "D1", "D2", "D3", "Wave" }, _catalog));

        [Test]
        public void TheShippedDancesFitTheShippedCatalog() {
            EmoteCatalog shipped = AssetDatabase.LoadAssetAtPath<EmoteCatalog>("Assets/Features/EmoteModule/GameResources/Configurations/EmoteCatalog_Default.asset");
            PoiDanceConfiguration configuration = AssetDatabase.LoadAssetAtPath<PoiDanceConfiguration>(
                "Assets/Features/PoiDanceModule/GameResources/Configurations/PoiDanceConfiguration_Default.asset");

            Assert.IsNotNull(shipped);
            Assert.IsNotNull(configuration);
            Assert.AreEqual(configuration.DanceTriggers.Count, PoiDanceCatalog.Resolve(configuration.DanceTriggers, shipped).Count);
        }

        private EmoteEntry Entry(string trigger, bool isLooping) {
            AnimationClip clip = new() { name = trigger };
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = isLooping;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            _created.Add(clip);
            return new EmoteEntry(trigger, trigger, clip);
        }
    }
}
