using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.DioramaModule.Editor.Tests {
    // Guards the prefab: the toy look is off until a visit, and the player can aim at the television.
    public sealed class DioramaTelevisionGuardTests {
        private const string PREFAB = "Assets/Features/DioramaModule/GameResources/Prefabs/DioramaTelevision.prefab";

        private GameObject _television;

        [SetUp]
        public void SetUp() =>
            _television = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB);

        [Test]
        public void TheToyLookIsOffAndHasItsOverrides() {
            Volume volume = _television.GetComponentInChildren<Volume>(true);

            Assert.IsFalse(volume.enabled, "The toy look would cover the whole game.");
            Assert.IsTrue(volume.sharedProfile.TryGet(out DepthOfField depthOfField));
            Assert.AreEqual(DepthOfFieldMode.Bokeh, depthOfField.mode.value);
            Assert.IsTrue(volume.sharedProfile.TryGet(out ColorAdjustments _));
        }

        [Test]
        public void TheTelevisionCanBeAimedAt() {
            DioramaTelevision television = _television.GetComponentInChildren<DioramaTelevision>();

            Assert.AreEqual(LayerMask.NameToLayer("Interactable"), television.gameObject.layer);
            Assert.IsNotNull(television.GetComponent<Collider>());
        }
    }
}
