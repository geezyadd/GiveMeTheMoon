using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    [TestFixture(0)]
    [TestFixture(1)]
    [TestFixture(2)]
    public sealed class PlaneDissolveTests {
        private const string CONFIGURATION = "Assets/Features/PlaneModule/GameResources/Configurations/PlaneConfiguration_Default.asset";

        private readonly int _model;
        private PlaneConfiguration _configuration;
        private PlaneVehicle _plane;

        public PlaneDissolveTests(int model) =>
            _model = model;

        [SetUp]
        public void SetUp() {
            _configuration = AssetDatabase.LoadAssetAtPath<PlaneConfiguration>(CONFIGURATION);
            _plane = Object.Instantiate(_configuration.Models[_model].VehiclePrefab);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_plane.gameObject);

        [Test]
        public void EveryMeshOfThePlaneThatIsSeen_HasDissolvingMaterials() {
            foreach (MeshRenderer part in _plane.GetComponentsInChildren<MeshRenderer>())
                foreach (Material material in part.sharedMaterials) {
                    Material dissolving = _configuration.Dissolve.DissolvingOf(material);
                    Assert.IsNotNull(dissolving, $"{part.name}: {material.name}");
                    Assert.IsTrue(dissolving.HasProperty("_Dissolve"), dissolving.name);
                    if (material != dissolving)
                        Assert.AreEqual(material.GetColor("_BaseColor"), dissolving.GetColor("_BaseColor"), dissolving.name);
                }
        }

        [Test]
        public void WhenThePlaneHasAppeared_ThenItWearsItsUsualMaterials() {
            MeshRenderer part = _plane.GetComponentInChildren<MeshRenderer>();
            Material usual = part.sharedMaterial;
            PlaneDissolve dissolve = new(_plane.transform, _configuration.Dissolve, true);
            MaterialPropertyBlock shown = new();
            part.GetPropertyBlock(shown);
            Assert.AreEqual(_configuration.Dissolve.DissolvingOf(usual), part.sharedMaterial);
            Assert.AreEqual(1f, shown.GetFloat("_Dissolve"));

            dissolve.Step(_configuration.Dissolve.AppearSeconds);

            Assert.IsTrue(dissolve.IsOver);
            Assert.AreEqual(usual, part.sharedMaterial);
            Assert.IsFalse(part.HasPropertyBlock());
        }

        [Test]
        public void WhenThePlaneHasBlownUp_ThenAPartFliesOnBySpeed() {
            Vector3 velocity = Vector3.forward * 40f;
            PlaneDebrisMotion motion = new(velocity * _configuration.Damage.BurstSpeedShare, Vector3.up, _configuration.Damage.BurstSlowDown, 0);
            Vector3 position = Vector3.zero;
            for (float passed = 0f; passed < 3f; passed += 0.02f)
                position += motion.Step(position, 0.02f);

            Assert.Greater(position.z, 90f);
        }

        [Test]
        public void WhenAPartMeetsAWall_ThenItBouncesOff() {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = new Vector3(5000f, 0f, 20f);
            wall.transform.localScale = new Vector3(50f, 50f, 2f);
            Physics.SyncTransforms();
            Vector3 position = new(5000f, 0f, 0f);
            PlaneDebrisMotion motion = new(Vector3.forward * 40f, Vector3.up, 0f, 1);
            for (float passed = 0f; passed < 1f; passed += 0.02f) {
                position += motion.Step(position, 0.02f);
                Assert.Less(position.z, 19f);
            }

            Object.DestroyImmediate(wall);
            Assert.Less(motion.Velocity.z, 0f);
        }

        [Test]
        public void ALostWing_HasTimeToDissolve() =>
            Assert.Greater(_configuration.Damage.WingSeconds, _configuration.Dissolve.VanishSeconds);
    }
}
