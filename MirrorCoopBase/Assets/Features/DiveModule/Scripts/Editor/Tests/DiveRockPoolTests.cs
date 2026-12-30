using System;
using System.Collections.Generic;
using System.Linq;
using Features.DiveModule.Leading;
using Features.DiveModule.Pooling;
using Features.DiveModule.Props;
using Features.DiveModule.Veins;
using Features.ExplosionModule.Contracts;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Features.DiveModule.Editor.Tests {
    // A rock out of the pool is a new rock, and whoever held the old one sees that it is gone.
    public sealed class DiveRockPoolTests {
        private const string PREFABS = "Assets/Features/DiveModule/GameResources/Prefabs";
        private const string FIELD = "Assets/Features/DiveModule/GameResources/Configurations/DiveAsteroidFieldConfiguration_Default.asset";

        // Dive components that keep nothing of a rock past its life: they are set anew at every spawn, or keep the rock out of
        // the pool (the door).
        private static readonly HashSet<Type> NothingToReset = new() {
            typeof(DiveAsteroidHitbox), typeof(DiveAsteroidCracks), typeof(DiveRockVeinLight), typeof(DivePropDoor)
        };

        private GameObject _rock;

        [TearDown]
        public void TearDown() {
            if (_rock != null)
                Object.DestroyImmediate(_rock);
        }

        [Test]
        public void EveryComponentOfARockIsResetOrKnownToNeedNone() {
            int rocks = 0;
            foreach (GameObject prefab in RockPrefabs()) {
                rocks++;
                foreach (MonoBehaviour part in prefab.GetComponentsInChildren<MonoBehaviour>(true)) {
                    Type type = part.GetType();
                    if (type.Assembly == typeof(DiveAsteroid).Assembly)
                        Assert.That(part is IDiveRockPart || NothingToReset.Contains(type), $"{prefab.name}: {type.Name}");
                }
            }

            Assert.That(rocks, Is.GreaterThan(0));
        }

        [Test]
        public void WhenARocksBodyWasChanged_ThenItGoesBackToWhatItWas() {
            _rock = Object.Instantiate(RockPrefabs().First());
            var body = _rock.GetComponent<Rigidbody>();
            float turn = body.maxAngularVelocity;
            float push = body.maxDepenetrationVelocity;
            bool gravity = body.useGravity;
            var start = new DiveRockBodyStart(body);
            body.detectCollisions = false;
            body.useGravity = gravity == false;
            body.maxAngularVelocity = turn * 0.01f;
            body.maxDepenetrationVelocity = 1.5f;
            body.isKinematic = true;

            start.PutBack(body);

            Assert.That(body.detectCollisions, Is.True);
            Assert.That(body.isKinematic, Is.False);
            Assert.That(body.useGravity, Is.EqualTo(gravity));
            Assert.That(body.maxAngularVelocity, Is.EqualTo(turn).Within(0.001f));
            Assert.That(body.maxDepenetrationVelocity, Is.EqualTo(push).Within(push * 0.001f));
        }

        [Test]
        public void WhenThereIsNoRock_ThenItsTicketSaysSo() {
            Assert.That(new DiveRockTicket(null).IsThere, Is.False);
            Assert.That(default(DiveRockTicket).IsThere, Is.False);
        }

        [Test]
        public void WhenAFlyingRockIsSwitchedOff_ThenItsFlightIsOver() {
            _rock = new GameObject("Rock");
            var flight = new DiveRockFlight(_rock.AddComponent<Rigidbody>(), new Pose(Vector3.one, Quaternion.identity),
                Vector3.up, 90f, 10f);
            Assert.That(flight.Advance(0.1f), Is.True);

            _rock.SetActive(false);

            Assert.That(flight.Advance(0.1f), Is.False);
        }

        [Test]
        public void WhenAGroupForgetsARock_ThenItsCollidersAreSolidToTheOthersAgain() {
            _rock = new GameObject("Rock");
            var other = new GameObject("Other");
            try {
                Collider gone = _rock.AddComponent<SphereCollider>();
                Collider held = other.AddComponent<SphereCollider>();
                var group = new DiveRockGroup(Vector3.zero, new NoReceivers());
                group.Add(_rock.AddComponent<Rigidbody>());
                group.Add(other.AddComponent<Rigidbody>());
                Assert.That(Physics.GetIgnoreCollision(gone, held), Is.True);

                _rock.SetActive(false);
                group.Forget(_rock.GetComponent<Rigidbody>());
                _rock.SetActive(true);

                Assert.That(Physics.GetIgnoreCollision(gone, held), Is.False);
            }
            finally {
                Object.DestroyImmediate(other);
            }
        }

        [Test]
        public void TheStockHoldsAllThePiecesOfTheBiggestRock() {
            DiveAsteroidSizeClass[] classes = AssetDatabase.LoadAssetAtPath<DiveAsteroidFieldConfiguration>(FIELD).SizeClasses;
            int biggest = Array.FindIndex(classes, sizeClass => sizeClass.Name == "Crystal T5");

            int[] counts = DiveRockStockRule.CountsOf(classes, 2);

            int broken = biggest;
            int expected = 2;
            int piece;
            while ((piece = Array.FindIndex(classes, sizeClass => sizeClass.Name == classes[broken].ShardClassName)) >= 0) {
                expected *= classes[broken].ShardCount;
                Assert.That(counts[piece], Is.EqualTo(expected), classes[piece].Name);
                broken = piece;
            }

            Assert.That(broken, Is.Not.EqualTo(biggest));
            Assert.That(counts[biggest], Is.Zero);
        }

        [TestCase(0f, 0)]
        [TestCase(1f, 16)]
        [TestCase(0.5f, 8)]
        [TestCase(3f, 16)]
        public void ACrystalsGlowTakesTheNearestStep(float glow, int step) =>
            Assert.That(DiveCrystalDrawer.StepOf(glow), Is.EqualTo(step));

        private sealed class NoReceivers : IExplosionReceiverRegistry {
            public void Add(IExplosionReceiver receiver) {
            }

            public void Remove(IExplosionReceiver receiver) {
            }
        }

        private static IEnumerable<GameObject> RockPrefabs() =>
            AssetDatabase.FindAssets("t:Prefab", new[] { PREFABS })
                .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(prefab => prefab.TryGetComponent(out DiveAsteroid _));
    }
}
