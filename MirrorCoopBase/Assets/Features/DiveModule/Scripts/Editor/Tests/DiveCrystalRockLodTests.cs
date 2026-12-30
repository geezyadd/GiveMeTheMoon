using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveCrystalRockLodTests {
        private const string PREFABS = "Assets/Features/DiveModule/GameResources/Prefabs/DiveCrystalRock_";
        private static readonly int LEAST_HEIGHT = Shader.PropertyToID("_LeastHeight");

        // A far rock drawn as data takes a rock's size for 1; an object of another LOD size would show another model.
        [Test]
        public void Rock_HasTheSameLodsAsAnObjectAndAsData(
            [Values("Seed", "T0", "T1", "T2", "T3", "T4", "T5")] string tier) =>
            Assert.AreEqual(1f, LodsOf(tier).size);

        // Or the rock vanishes at once instead of dissolving, or is gone before its LOD ends.
        [Test]
        public void FarModel_DissolvesByTheEndOfItsLod(
            [Values("Seed", "T0", "T1", "T2", "T3", "T4", "T5")] string tier) {
            LOD[] lods = LodsOf(tier).GetLODs();
            LOD last = lods[lods.Length - 1];
            int count = 0;
            foreach (Renderer renderer in last.renderers) {
                if (renderer.sharedMaterial.HasProperty(LEAST_HEIGHT) == false)
                    continue;

                count++;
                Assert.AreEqual(last.screenRelativeTransitionHeight, renderer.sharedMaterial.GetFloat(LEAST_HEIGHT), 1e-5f);
            }

            Assert.AreEqual(1, count);
        }

        private static LODGroup LodsOf(string tier) =>
            AssetDatabase.LoadAssetAtPath<GameObject>(PREFABS + tier + ".prefab").GetComponent<LODGroup>();
    }
}
