using System;
using System.Collections.Generic;
using System.Linq;
using Features.HintModule.Contracts;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.HintModule.Editor.Tests {
    public sealed class HintLineServiceTests {
        private const string KEY = "E";

        private GameObject _object;
        private HintCatalog _catalog;

        [SetUp]
        public void SetUp() {
            _object = new GameObject(nameof(HintLineServiceTests));
            _catalog = ScriptableObject.CreateInstance<HintCatalog>();
            SerializedObject catalog = new(_catalog);
            SerializedProperty hints = catalog.FindProperty("_hints");
            AddDefinition(hints, HintType.Grab, "Grab", HintInput.Interact);
            AddDefinition(hints, HintType.Sit, "Sit", HintInput.Interact);
            AddDefinition(hints, HintType.NeedsWrench, "Needs a wrench", HintInput.None);
            catalog.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(_object);
            Object.DestroyImmediate(_catalog);
        }

        [Test]
        public void WhenObjectHasSeveralHints_ThenEachIsALineInOrder() {
            InteractionHint hint = AddHint(new[] { HintType.Grab, HintType.Sit }, new HintType[0], null);

            IReadOnlyList<HintLine> lines = CreateService().Build(new HintType[0], hint, true, null);

            CollectionAssert.AreEqual(new[] { "Grab", "Sit" }, lines.Select(line => line.Text));
            Assert.AreEqual(KEY, lines[0].Key);
        }

        [Test]
        public void WhenObjectCannotBeUsed_ThenUnusableHintsHaveNoKey() {
            InteractionHint hint = AddHint(new[] { HintType.Grab }, new[] { HintType.NeedsWrench }, null);

            IReadOnlyList<HintLine> lines = CreateService().Build(new HintType[0], hint, false, null);

            Assert.AreEqual("Needs a wrench", lines.Single().Text);
            Assert.IsEmpty(lines.Single().Key);
        }

        [Test]
        public void WhenProviderKnowsTheObject_ThenItsHintsReplaceTheObjectsOwn() {
            InteractionHint hint = AddHint(new[] { HintType.Grab }, new HintType[0], null);

            IReadOnlyList<HintLine> lines = CreateService(new SitProvider()).Build(new HintType[0], hint, true, null);

            Assert.AreEqual("Sit", lines.Single().Text);
        }

        [Test]
        public void WhenSeveralHintComponents_ThenTheOneOfTheSourceWins() {
            BoxCollider unrelated = _object.AddComponent<BoxCollider>();
            Light source = _object.AddComponent<Light>();
            AddHint(new[] { HintType.Grab }, new HintType[0], unrelated);
            InteractionHint expected = AddHint(new[] { HintType.Sit }, new HintType[0], source);

            Assert.AreSame(expected, InteractionHint.FindFor(source));
        }

        [Test]
        public void WhenPlainObjectIsAimedAt_ThenItsHintIsFoundFromTheCollider() {
            InteractionHint expected = AddHint(new[] { HintType.Grab }, new HintType[0], null);
            GameObject child = new("Child");
            child.transform.SetParent(_object.transform);

            Assert.AreSame(expected, InteractionHint.FindFor(child.AddComponent<BoxCollider>()));
        }

        [Test]
        public void WhenItemIsHeld_ThenItsHeldHintsFollowTheHoveredOnes() {
            InteractionHint hovered = AddHint(new[] { HintType.Grab }, new HintType[0], null);
            InteractionHint held = AddHint(new[] { HintType.Grab }, new HintType[0], null, HintType.NeedsWrench);

            IReadOnlyList<HintLine> lines = CreateService().Build(new HintType[0], hovered, true, held);

            CollectionAssert.AreEqual(new[] { "Grab", "Needs a wrench" }, lines.Select(line => line.Text));
        }

        [Test]
        public void WhenNothingIsHovered_ThenOnlyHeldHintsAreShown() {
            InteractionHint held = AddHint(new[] { HintType.Grab }, new HintType[0], null, HintType.Sit);

            Assert.AreEqual("Sit", CreateService().Build(new HintType[0], null, false, held).Single().Text);
        }

        [Test]
        public void WhenHoveredAndHeldShareAHint_ThenItIsOneLine() {
            InteractionHint hovered = AddHint(new[] { HintType.Sit }, new HintType[0], null);
            InteractionHint held = AddHint(new[] { HintType.Grab }, new HintType[0], null, HintType.Sit);

            Assert.AreEqual("Sit", CreateService().Build(new HintType[0], hovered, true, held).Single().Text);
        }

        [Test]
        public void WhenThereIsAGuide_ThenItsLineIsFirst() {
            InteractionHint hovered = AddHint(new[] { HintType.Grab }, new HintType[0], null);

            IReadOnlyList<HintLine> lines = CreateService().Build(new[] { HintType.Sit }, hovered, true, null);

            CollectionAssert.AreEqual(new[] { "Sit", "Grab" }, lines.Select(line => line.Text));
        }

        private HintLineService CreateService(params IHintStateProvider[] providers) =>
            new(_catalog, new FixedKeyLabelService(), providers.ToList());

        private InteractionHint AddHint(HintType[] hints, HintType[] unusableHints, Component source, params HintType[] heldHints) {
            InteractionHint hint = _object.AddComponent<InteractionHint>();
            SerializedObject serialized = new(hint);
            SetTypes(serialized.FindProperty("_hints"), hints);
            SetTypes(serialized.FindProperty("_unusableHints"), unusableHints);
            SetTypes(serialized.FindProperty("_heldHints"), heldHints);
            serialized.FindProperty("_source").objectReferenceValue = source;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return hint;
        }

        private static void SetTypes(SerializedProperty property, HintType[] types) {
            property.arraySize = types.Length;
            for (int i = 0; i < types.Length; i++)
                property.GetArrayElementAtIndex(i).intValue = (int)types[i];
        }

        private static void AddDefinition(SerializedProperty hints, HintType type, string text, HintInput input) {
            hints.arraySize++;
            SerializedProperty definition = hints.GetArrayElementAtIndex(hints.arraySize - 1);
            definition.FindPropertyRelative("_type").intValue = (int)type;
            definition.FindPropertyRelative("_text").stringValue = text;
            definition.FindPropertyRelative("_input").intValue = (int)input;
        }

        private sealed class FixedKeyLabelService : IHintKeyLabelService {
            public string GetLabel(HintInput input) =>
                input == HintInput.None ? string.Empty : KEY;
        }

        private sealed class SitProvider : IHintStateProvider {
            public event Action OnStateChanged { add { } remove { } }

            public bool TrySelect(InteractionHint hint, List<HintType> selected) {
                selected.Add(HintType.Sit);
                return true;
            }
        }
    }
}
