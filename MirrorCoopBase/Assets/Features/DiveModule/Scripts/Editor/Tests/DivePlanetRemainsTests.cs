using Features.DiveModule.Planet;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DivePlanetRemainsTests {
        private GameObject _rock;

        [SetUp]
        public void SetUp() =>
            _rock = GameObject.CreatePrimitive(PrimitiveType.Cube);

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_rock);

        [Test]
        public void ARockEndsExactlyAtItsPlace() {
            Quaternion rotation = Quaternion.Euler(10f, 20f, 30f);
            _rock.transform.SetPositionAndRotation(new Vector3(100f, 20f, 5f), rotation);
            Pose end = Path().At(1f, out Vector3 scale);

            Assert.Less(Vector3.Distance(new Vector3(100f, 20f, 5f), end.position), 0.001f);
            Assert.Less(Quaternion.Angle(rotation, end.rotation), 0.1f);
            Assert.AreEqual(Vector3.one, scale);
        }

        [Test]
        public void ARockFliesOutEverSlower() {
            _rock.transform.position = new Vector3(100f, 0f, 0f);
            DivePlanetRemainsPath path = Path();
            float start = path.At(0f, out _).position.x;
            float first = path.At(0.2f, out _).position.x - start;
            float last = path.At(1f, out _).position.x - path.At(0.8f, out _).position.x;

            Assert.AreEqual(40f, start, 0.01f);
            Assert.Greater(first, last);
            Assert.Greater(last, 0f);
        }

        [Test]
        public void AFarHugeRockStartsWhollyInsideThePlanet() {
            _rock.transform.position = new Vector3(1000f, 0f, 0f);
            _rock.transform.localScale = Vector3.one * 2000f;
            Pose start = Path().At(0f, out Vector3 scale);

            float halfDiagonal = scale.x * 0.5f * Mathf.Sqrt(3f);
            Assert.LessOrEqual(start.position.magnitude + halfDiagonal, 300.1f);
        }

        [Test]
        public void ABallInsideASolidOrAcrossItsSurfaceTouchesIt() {
            Object.DestroyImmediate(_rock.GetComponent<BoxCollider>());
            MeshCollider solid = _rock.AddComponent<MeshCollider>();
            _rock.transform.position = new Vector3(5000f, 0f, 0f);
            _rock.transform.localScale = Vector3.one * 10f;
            Physics.SyncTransforms();
            DiveSolidProbe probe = new();

            Assert.IsTrue(probe.Touches(solid, new Vector3(5001f, 1f, 0.5f), 0.5f));
            Assert.IsTrue(probe.Touches(solid, new Vector3(5005.2f, 1f, 0.5f), 0.5f));
            Assert.IsFalse(probe.Touches(solid, new Vector3(5006f, 1f, 0.5f), 0.5f));
        }

        private DivePlanetRemainsPath Path() =>
            new(_rock.transform, _rock.GetComponent<MeshRenderer>().bounds, Vector3.zero, 0.6f, 300f, 25f);
    }
}
