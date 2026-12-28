using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneBurstTests {
        private const string CONFIGURATION = "Assets/Features/PlaneModule/GameResources/Configurations/PlaneConfiguration_Default.asset";

        private PlaneConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = AssetDatabase.LoadAssetAtPath<PlaneConfiguration>(CONFIGURATION);

        [Test]
        public void TheFirstMomentIsSlow_ThenThePaceIsTheUsual() {
            PlaneBurstPace pace = new(_configuration.Burst);
            Assert.AreEqual(_configuration.Burst.SlowShare, pace.Share, 0.001f);

            pace.Step(_configuration.Burst.SlowSeconds);

            Assert.AreEqual(1f, pace.Share);
        }

        [Test]
        public void EveryPieceOfTheFuselage_CanDissolveAndIsMostlyPainted([Values(0, 1, 2)] int model) {
            foreach (MeshRenderer piece in _configuration.Models[model].VehiclePrefab.Wreck.GetComponentsInChildren<MeshRenderer>()) {
                foreach (Material material in piece.sharedMaterials)
                    Assert.IsNotNull(_configuration.Dissolve.DissolvingOf(material), $"{piece.name}: {material.name}");

                Mesh mesh = piece.GetComponent<MeshFilter>().sharedMesh;
                for (int i = 0; i < mesh.subMeshCount; i++)
                    if (piece.sharedMaterials[i].name == "PlaneTorn")
                        Assert.Less(mesh.GetIndexCount(i), mesh.GetIndexCount(1 - i), piece.name);
            }
        }

        [Test]
        public void WhenAWingIsHit_ThenItIsMoreWorn() {
            PlaneWingHealth health = new(_configuration.Damage, 100f);
            Assert.AreEqual(0f, health.WornShare(PlaneWingSides.Left));

            health.Damage(PlaneWingSides.Left, 3f, 0d);

            Assert.Greater(health.WornShare(PlaneWingSides.Left), 0f);
            Assert.AreEqual(0f, health.WornShare(PlaneWingSides.Right));
        }

        [Test]
        public void WhenTheShakeEnds_ThenTheViewIsStill() {
            PlaneViewShake shake = new();
            shake.Apply(5f, 1f);
            shake.Apply(0f, 0f);

            Assert.AreEqual(0f, shake.Degrees);
            Assert.AreEqual(Vector3.zero, shake.Offset);
        }
    }
}
