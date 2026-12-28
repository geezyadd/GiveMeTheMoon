using System.Collections.Generic;
using Features.DioramaModule.Level;
using Features.GrappleModule;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Tests {
    [TestFixture("Assets/Features/DioramaModule/GameResources/Prefabs/DioramaMoat.prefab")]
    [TestFixture("Assets/Features/DioramaModule/GameResources/Prefabs/DioramaCube.prefab")]
    [TestFixture("Assets/Features/DioramaModule/GameResources/Prefabs/DioramaMaze.prefab")]
    [TestFixture("Assets/Features/DioramaModule/GameResources/Prefabs/DioramaClaw.prefab")]
    public sealed class DioramaLevelGuardTests {
        private static readonly HashSet<string> OPTIONAL = new() { "_openAfter", "_tour", "_collider", "_visit", "_stand", "_console", "_cartridge", "_progress" };

        private readonly string _path;

        private GameObject _prefab;

        public DioramaLevelGuardTests(string path) =>
            _path = path;

        [OneTimeSetUp]
        public void LoadPrefab() =>
            _prefab = AssetDatabase.LoadAssetAtPath<GameObject>(_path);

        [Test]
        public void WhenThePrefabIsLoaded_ThenTheRopeCannotCrossTheLevel() =>
            Assert.IsNotNull(_prefab.GetComponentInChildren<DioramaLevelPiece>(true).GetComponentInParent<RopeProof>(true));

        [Test]
        public void WhenThePrefabIsLoaded_ThenTheGlassCameraIsOff() =>
            Assert.IsFalse(_prefab.GetComponentInChildren<Camera>(true).enabled);

        [Test]
        public void WhenThePrefabIsLoaded_ThenNoFieldIsEmptyButTheOptionalOnes() {
            foreach (MonoBehaviour component in _prefab.GetComponentsInChildren<MonoBehaviour>(true)) {
                Assert.IsNotNull(component, "A script is missing.");
                if (component.GetType().Assembly != typeof(DioramaLevelPiece).Assembly)
                    continue;

                SerializedProperty property = new SerializedObject(component).GetIterator();
                while (property.NextVisible(true))
                    if (property.propertyType == SerializedPropertyType.ObjectReference && OPTIONAL.Contains(property.name) == false)
                        Assert.IsNotNull(property.objectReferenceValue, $"{component.name}.{property.propertyPath}");
            }
        }
    }
}
