using System.Collections.Generic;
using System.Linq;
using Features.DiveModule.Props;
using Mirror;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The props of the field: prefabs a longest side of 1 m, so a size class's size is the prop's real length.
    public sealed class DivePropPrefabTests {
        private const string FADING_SHADER = "GiveMeTheMoon/View Fade Lit";
        private const string FOLDER = "Assets/Features/DiveModule/GameResources/Prefabs/Props";

        private static IEnumerable<string> Props =>
            AssetDatabase.FindAssets("t:Prefab", new[] { FOLDER }).Select(AssetDatabase.GUIDToAssetPath);

        [TestCaseSource(nameof(Props))]
        public void Prop_CanBeSpawnedHookedAndDrawnFromAfar(string path) {
            var prop = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            Assert.That(prop.GetComponent<NetworkIdentity>().assetId, Is.Not.Zero, "no network id");
            Assert.That(prop.GetComponent<DiveAsteroid>(), Is.Not.Null);
            Assert.That(prop.GetComponentsInChildren<Collider>().Any(hit => hit.isTrigger == false), "nothing to hook");
            Renderer[] renderers = prop.GetComponentsInChildren<MeshRenderer>();
            Assert.That(prop.GetComponent<LODGroup>().GetLODs().SelectMany(lod => lod.renderers), Is.EquivalentTo(renderers));
            Assert.That(renderers.All(renderer => renderer.sharedMaterial.enableInstancing), "far props are drawn instanced");
            Assert.That(renderers.All(renderer => renderer.sharedMaterial.shader.name == FADING_SHADER), "it would block the view");
        }

        [TestCaseSource(nameof(Props))]
        public void Prop_LongestSideIsOneMetre(string path) {
            Renderer[] renderers = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<MeshRenderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer renderer in renderers)
                bounds.Encapsulate(renderer.bounds);

            Assert.That(Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z), Is.EqualTo(1f).Within(0.01f));
        }

        [TestCaseSource(nameof(Props))]
        public void Door_SwingsUnseenAndTouchesNothing(string path) {
            var prop = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            HingeJoint[] hinges = prop.GetComponentsInChildren<HingeJoint>(true);

            Assert.That(hinges.Length, Is.EqualTo(prop.GetComponents<DivePropDoor>().Length));
            foreach (HingeJoint hinge in hinges) {
                Assert.That(hinge.gameObject.activeSelf, Is.False, "the joint would start at the prefab's size");
                Assert.That(hinge.GetComponentsInChildren<Collider>(true), Is.Empty);
                Assert.That(hinge.connectedBody, Is.EqualTo(prop.GetComponent<Rigidbody>()));
            }
        }
    }
}
