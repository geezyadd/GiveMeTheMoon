using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.NewYearModule.Editor.Tests {
    public sealed class NewYearLookTests {
        private const string PLAYER = "Assets/Features/PlayerModule/GameResources/Prefabs/DummyPlayer.prefab";
        private const string PREVIEW = "Assets/Features/CustomizationModule/GameResources/Prefabs/CustomizationPreviewRig.prefab";
        private const string PILOT = "Assets/Features/PlaneModule/GameResources/Prefabs/PlanePilotFigure.prefab";
        private const string TREE = "Assets/Features/NewYearModule/GameResources/Prefabs/NewYearTree.prefab";

        // A bone of another name would leave the hat behind or bend it.
        [TestCase(PLAYER)]
        [TestCase(PREVIEW)]
        [TestCase(PILOT)]
        public void HatIsOnTheSameBonesAsTheCap(string path) {
            SkinnedMeshRenderer[] skins = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<SkinnedMeshRenderer>(true);
            SkinnedMeshRenderer cap = skins.Single(skin => skin.name == "Courier Cap");
            SkinnedMeshRenderer hat = skins.Single(skin => skin.name == "New Year Hat");

            Assert.AreEqual(hat.sharedMesh.bindposes.Length, hat.bones.Length);
            CollectionAssert.IsSubsetOf(hat.bones, cap.bones);
        }

        // The space haze takes what writes no depth normals for empty space, and the tree looks see-through.
        [Test]
        public void TreeWritesDepthNormals() {
            foreach (Renderer part in AssetDatabase.LoadAssetAtPath<GameObject>(TREE).GetComponentsInChildren<Renderer>(true))
                Assert.GreaterOrEqual(part.sharedMaterial.FindPass("DepthNormalsOnly"), 0, part.name);
        }

        [Test]
        public void ModelIsOnFromTheStartAndTellsOnlyOfChanges() {
            NewYearModel model = new();
            int changes = 0;
            model.Changed += () => changes++;

            Assert.IsTrue(model.IsOn);
            model.IsOn = true;
            Assert.AreEqual(0, changes);
            model.IsOn = false;
            Assert.AreEqual(1, changes);
        }
    }
}
