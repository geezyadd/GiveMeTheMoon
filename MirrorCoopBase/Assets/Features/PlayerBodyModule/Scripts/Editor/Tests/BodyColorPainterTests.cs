using NUnit.Framework;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor.Tests {
    public sealed class BodyColorPainterTests {
        private static readonly int _baseColorId = Shader.PropertyToID("_BaseColor");

        private GameObject _model;
        private MeshRenderer _renderer;
        private Material _suitMaterial;
        private Material _bodyMaterial;
        private Material _otherMaterial;

        [SetUp]
        public void SetUp() {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            _suitMaterial = new Material(shader);
            _bodyMaterial = new Material(shader);
            _otherMaterial = new Material(shader);
            _model = new GameObject("Model");
            _renderer = _model.AddComponent<MeshRenderer>();
            _renderer.sharedMaterials = new[] { _suitMaterial, _otherMaterial, _bodyMaterial };
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(_model);
            Object.DestroyImmediate(_suitMaterial);
            Object.DestroyImmediate(_bodyMaterial);
            Object.DestroyImmediate(_otherMaterial);
        }

        [Test]
        public void WhenPainted_ThenTheSuitSlotGetsTheSuitColour() {
            Paint();

            AssertSlotColor(0, Color.red);
        }

        [Test]
        public void WhenPainted_ThenTheBodySlotGetsTheBodyColour() {
            Paint();

            AssertSlotColor(2, Color.green);
        }

        [Test]
        public void WhenPainted_ThenAnotherMaterialsSlotStaysUntinted() {
            Paint();

            MaterialPropertyBlock block = new();
            _renderer.GetPropertyBlock(block, 1);
            Assert.IsFalse(block.HasColor(_baseColorId));
        }

        [Test]
        public void WhenPainted_ThenTheSharedMaterialsStayUntouched() {
            Color suitBefore = _suitMaterial.GetColor(_baseColorId);

            Paint();

            Assert.AreSame(_suitMaterial, _renderer.sharedMaterials[0]);
            Assert.AreEqual(suitBefore, _suitMaterial.GetColor(_baseColorId));
        }

        private void Paint() =>
            new BodyColorPainter(new Renderer[] { _renderer }, _suitMaterial, _bodyMaterial).Paint(Color.red, Color.green);

        private void AssertSlotColor(int slotIndex, Color expected) {
            MaterialPropertyBlock block = new();
            _renderer.GetPropertyBlock(block, slotIndex);
            Color actual = block.GetColor(_baseColorId);
            Assert.AreEqual(expected.r, actual.r, 0.01f);
            Assert.AreEqual(expected.g, actual.g, 0.01f);
            Assert.AreEqual(expected.b, actual.b, 0.01f);
        }
    }
}
