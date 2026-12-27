using System;
using System.Linq;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.HintModule.Contracts;
using Features.InputModule.Realization.Scripts.Generated;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace Features.HintModule.Editor.Tests {
    public sealed class HintCatalogGuardTests {
        private const int MAX_TEXT_LENGTH = 24;

        private HintCatalog _catalog;

        [SetUp]
        public void SetUp() =>
            _catalog = AddressableConfigurationLoader.Load<HintCatalog>(Address.Configurations.HintCatalog_Default);

        [Test]
        public void EveryHintTypeHasOneShortText() {
            foreach (HintType type in Enum.GetValues(typeof(HintType)).Cast<HintType>().Where(type => type != HintType.None)) {
                HintDefinition definition = _catalog.Hints.Single(hint => hint.Type == type);
                Assert.IsNotEmpty(definition.Text, $"The hint {type} has no text.");
                Assert.LessOrEqual(definition.Text.Length, MAX_TEXT_LENGTH, $"The hint {type} is too long.");
            }
        }

        [Test]
        public void KeyLabelsComeFromTheBindings() {
            InputActions inputActions = new();
            try {
                HintKeyLabelService labels = new(inputActions);

                Assert.AreEqual("E", labels.GetLabel(HintInput.Interact));
                Assert.AreEqual("LMB", labels.GetLabel(HintInput.Fire));
                Assert.AreEqual("Q", labels.GetLabel(HintInput.Release));
                Assert.AreEqual("R", labels.GetLabel(HintInput.ReleaseRope));
                Assert.AreEqual("RMB", labels.GetLabel(HintInput.Grapple));
                Assert.AreEqual("MOUSE", labels.GetLabel(HintInput.Look));
                Assert.AreEqual("WASD", labels.GetLabel(HintInput.Move));
                Assert.AreEqual("AD", labels.GetLabel(HintInput.Sides));
                Assert.AreEqual("SHIFT", labels.GetLabel(HintInput.Sprint));
                Assert.IsEmpty(labels.GetLabel(HintInput.None));
            } finally {
                Object.DestroyImmediate(inputActions.asset);
            }
        }
    }
}
