using System.Linq;
using Features.DioramaModule.Stand;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.DioramaModule.Editor.Tests {
    // Guards the prefab: the toy look is off until a visit, and the player can aim at the television.
    public sealed class DioramaTelevisionGuardTests {
        private const string PREFAB = "Assets/Features/DioramaModule/GameResources/Prefabs/DioramaTelevision.prefab";
        private const string MOAT_PREFAB = "Assets/Features/DioramaModule/GameResources/Prefabs/DioramaMoat.prefab";
        private const string CUBE_PREFAB = "Assets/Features/DioramaModule/GameResources/Prefabs/DioramaCube.prefab";
        private const string MAZE_PREFAB = "Assets/Features/DioramaModule/GameResources/Prefabs/DioramaMaze.prefab";
        private const string GRADE = "Assets/Features/DioramaModule/GameResources/Profiles/DioramaGrade.asset";

        private GameObject _television;

        [SetUp]
        public void SetUp() =>
            _television = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB);

        [TestCase(PREFAB)]
        [TestCase(MOAT_PREFAB)]
        [TestCase(CUBE_PREFAB)]
        [TestCase(MAZE_PREFAB)]
        public void TheToyLookIsOffAndHasItsOverrides(string prefab) {
            GameObject diorama = AssetDatabase.LoadAssetAtPath<GameObject>(prefab);
            Volume[] volumes = diorama.GetComponentInChildren<DioramaMiniature>(true).GetComponents<Volume>();

            Assert.AreEqual(2, volumes.Length, "The blur and the colours.");
            Assert.IsTrue(volumes.All(volume => volume.enabled == false), "The toy look would cover the whole game.");
            Assert.IsTrue(volumes[0].sharedProfile.TryGet(out DepthOfField depthOfField));
            Assert.AreEqual(DepthOfFieldMode.Bokeh, depthOfField.mode.value);
            Assert.AreEqual(GRADE, AssetDatabase.GetAssetPath(volumes[1].sharedProfile), "Every diorama has the same colours.");
        }

        [TestCase(PREFAB)]
        [TestCase(MOAT_PREFAB)]
        [TestCase(CUBE_PREFAB)]
        [TestCase(MAZE_PREFAB)]
        public void EveryPartGoesAwayWithTheStand(string prefab) {
            GameObject diorama = AssetDatabase.LoadAssetAtPath<GameObject>(prefab);
            SerializedProperty parts = new SerializedObject(diorama.GetComponent<DioramaStand>()).FindProperty("_parts");
            var listed = Enumerable.Range(0, parts.arraySize).Select(i => parts.GetArrayElementAtIndex(i).objectReferenceValue);

            CollectionAssert.AreEquivalent(diorama.transform.Cast<Transform>().Select(part => part.gameObject), listed);
        }

        [Test]
        public void WhenTheGameStarts_ThenTheTelevisionsAreOff() =>
            Assert.IsFalse(new DioramaStandsModel().IsOn);

        [Test]
        public void TheTelevisionCanBeAimedAt() {
            DioramaTelevision television = _television.GetComponentInChildren<DioramaTelevision>();

            Assert.AreEqual(LayerMask.NameToLayer("Interactable"), television.gameObject.layer);
            Assert.IsNotNull(television.GetComponent<Collider>());
        }
    }
}
