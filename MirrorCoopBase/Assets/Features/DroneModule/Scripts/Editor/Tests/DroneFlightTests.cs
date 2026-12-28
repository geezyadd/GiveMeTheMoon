using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using Features.DroneModule.Flight;
using NUnit.Framework;
using UnityEngine;

namespace Features.DroneModule.Editor.Tests {
    public sealed class DroneFlightTests {
        private const float STEP = 0.02f;
        // Far from whatever the open scene has.
        private static readonly Vector3 Origin = new(0f, 9000f, 0f);

        private readonly List<GameObject> _walls = new();
        private readonly DroneFlightSettings _settings = new();
        private DiveFarRockModel _farRocks;
        private DroneObstacles _obstacles;

        [SetUp]
        public void SetUp() {
            _farRocks = new DiveFarRockModel();
            _obstacles = new DroneObstacles(_farRocks, ~0);
        }

        [TearDown]
        public void TearDown() {
            foreach (GameObject wall in _walls)
                Object.DestroyImmediate(wall);
            _walls.Clear();
        }

        [Test]
        public void FliesStraightWithNothingInTheWay() =>
            Assert.Less(Fly(Vector3.zero, new DroneTarget(Origin + Vector3.forward * 40f, 1f)), 42f);

        [Test]
        public void FliesRoundAPlatformWithItsTargetRightUnderIt() {
            Wall(Vector3.zero, new Vector3(28f, 4f, 26f));

            Fly(Vector3.up * 8f, new DroneTarget(Origin + Vector3.down * 8f, 1f));
        }

        [Test]
        public void GetsOutOfABoxOpenOnOneSide() {
            Wall(new Vector3(0f, 0f, 6f), new Vector3(13f, 13f, 1f));
            Wall(new Vector3(6f, 0f, 0f), new Vector3(1f, 13f, 13f));
            Wall(new Vector3(-6f, 0f, 0f), new Vector3(1f, 13f, 13f));
            Wall(new Vector3(0f, 6f, 0f), new Vector3(13f, 1f, 13f));
            Wall(new Vector3(0f, -6f, 0f), new Vector3(13f, 1f, 13f));

            Fly(Vector3.zero, new DroneTarget(Origin + Vector3.forward * 30f, 1f));
        }

        [Test]
        public void FliesRoundAFarRockThatIsOnlyData() {
            _farRocks.Add(new DiveFarRock(Origin + Vector3.forward * 30f, Quaternion.identity, 25f, 0, 0, 0));

            Fly(Vector3.zero, new DroneTarget(Origin + Vector3.forward * 60f, 1f));
        }

        [Test]
        public void ReachesARockByItsSurfaceThoughItsCentreIsInside() {
            GameObject rock = Wall(Vector3.forward * 30f, Vector3.one * 8f);

            Fly(Vector3.zero, new DroneTarget(rock.transform.position, 8f * 0.6f + 2.5f, rock.transform));
        }

        [Test]
        public void GoesAfterARockThatDriftsALittleOutOfReach() {
            GameObject rock = Wall(Vector3.forward * 20f, Vector3.one * 3f);
            DroneRoute route = new(_obstacles, _settings);
            Vector3 position = Origin;
            for (int i = 0; i < 6; i++) {
                Fly(route, ref position, new DroneTarget(rock.transform.position, 4.3f, rock.transform));
                rock.transform.position += new Vector3(0.3f, 0.2f, 1.2f);
                Physics.SyncTransforms();
            }
        }

        [Test]
        public void LeavesARockThatHasDriftedAgainstIt() {
            Wall(Vector3.forward * 4.5f, Vector3.one * 8f);

            Fly(Vector3.zero, new DroneTarget(Origin + Vector3.forward * 20f, 1f));
        }

        [Test]
        public void LeavesAFarRockItTouches() {
            _farRocks.Add(new DiveFarRock(Origin + Vector3.forward * 12.9f, Quaternion.identity, 25f, 0, 0, 0));

            Fly(Vector3.zero, new DroneTarget(Origin + Vector3.forward * 40f, 1f));
        }

        [Test]
        public void ATouchedRockIsNotFlownThrough() {
            Wall(Vector3.forward * 4.5f, Vector3.one * 8f);
            Vector3 position = Origin;
            for (int i = 0; i < 200; i++) {
                Vector3 velocity = Vector3.forward * 10f;
                position = DroneMotion.Move(_obstacles, position, ref velocity, _settings.BodyRadius, STEP);
            }

            Assert.Less(position.z, 0.5f);
        }

        [Test]
        public void ARockThatFliesAtItPushesItAside() {
            GameObject rock = Wall(new Vector3(0.4f, 0.2f, 6f), Vector3.one * 2f);
            Vector3 position = Origin;
            for (int i = 0; i < 250; i++) {
                rock.transform.position += Vector3.back * (3f * STEP);
                Physics.SyncTransforms();
                position = DroneMotion.GiveWay(_obstacles, position, _settings.BodyRadius, STEP);
                Assert.IsFalse(Physics.CheckSphere(position, _settings.BodyRadius - 0.1f), $"step {i}");
            }
        }

        [Test]
        public void ADroneThatGetsNowhereGivesItsTargetUp() {
            DroneRoute route = new(_obstacles, _settings);
            DroneFlightState state = DroneFlightState.Flying;
            for (float time = 0f; time < _settings.StuckSeconds + 1f && state == DroneFlightState.Flying; time += STEP)
                state = route.Next(Origin, new DroneTarget(Origin + Vector3.forward * 20f, 1f), STEP, out _, out _);

            Assert.AreEqual(DroneFlightState.Unreachable, state);
        }

        [Test]
        public void ATargetWalledInIsUnreachable() {
            for (int axis = 0; axis < 3; axis++)
            foreach (int side in new[] { -1, 1 }) {
                Vector3 size = Vector3.one * 7f;
                size[axis] = 1f;
                Vector3 place = Vector3.forward * 20f;
                place[axis] += side * 3f;
                Wall(place, size);
            }

            DroneRoute route = new(_obstacles, _settings);
            DroneFlightState state = DroneFlightState.Flying;
            for (int i = 0; i < 2000 && state == DroneFlightState.Flying; i++)
                state = route.Next(Origin, new DroneTarget(Origin + Vector3.forward * 20f, 1f), STEP, out _, out _);

            Assert.AreEqual(DroneFlightState.Unreachable, state);
        }

        [Test]
        public void ABodyPushedAtAWallStopsAtIt() {
            Wall(Vector3.forward * 5f, new Vector3(10f, 10f, 0.2f));
            Vector3 position = Origin;
            for (int i = 0; i < 200; i++) {
                Vector3 velocity = Vector3.forward * 40f;
                position = DroneMotion.Move(_obstacles, position, ref velocity, _settings.BodyRadius, STEP);
            }

            Assert.Less(position.z, 5f - 0.1f - _settings.BodyRadius);
        }

        private float Fly(Vector3 from, in DroneTarget target) {
            Vector3 position = Origin + from;
            return Fly(new DroneRoute(_obstacles, _settings), ref position, target);
        }

        // Flies the way a drone does and returns how far it flew; its body never overlaps anything, but for what it touches
        // at the start, until it has left it.
        private float Fly(DroneRoute route, ref Vector3 position, in DroneTarget target) {
            bool isFree = false;
            Vector3 velocity = Vector3.zero;
            float flown = 0f;
            for (int i = 0; i < 3000; i++) {
                DroneFlightState state = route.Next(position, target, STEP, out Vector3 aim, out bool isLast);
                Assert.AreNotEqual(DroneFlightState.Unreachable, state);
                if (state == DroneFlightState.Arrived)
                    return flown;

                Vector3 toAim = aim - position;
                Vector3 wanted = toAim.normalized * Mathf.Min(16f, toAim.magnitude * 2f + (isLast ? 0.5f : 6f));
                velocity = Vector3.Lerp(velocity, toAim.magnitude > 0.01f ? wanted : Vector3.zero, 1f - Mathf.Exp(-3f * STEP));
                Vector3 next = DroneMotion.Move(_obstacles, position, ref velocity, _settings.BodyRadius, STEP);
                flown += Vector3.Distance(position, next);
                position = next;
                bool isTouching = Physics.CheckSphere(position, _settings.BodyRadius - 0.02f);
                isFree |= isTouching == false;
                Assert.IsFalse(isTouching && isFree, $"step {i}: in a wall at {position - Origin}");
                for (int slot = 0; slot < _farRocks.SlotCount; slot++)
                    if (_farRocks.TryGet(slot, out DiveFarRock rock))
                        Assert.Greater(Vector3.Distance(rock.Position, position), rock.Size * 0.5f);
            }

            Assert.Fail($"Not there in a minute: {position - Origin}");
            return flown;
        }

        private GameObject Wall(Vector3 place, Vector3 size) {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = Origin + place;
            wall.transform.localScale = size;
            _walls.Add(wall);
            Physics.SyncTransforms();
            return wall;
        }
    }
}
