using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneFeelTests {
        private const float STEP = 0.02f;
        private const string PLANE = "Assets/Features/PlaneModule/GameResources/Prefabs/EmeraldZeroPlane.prefab";

        [Test]
        public void WhenTheBoostIsHeld_ThenThePlaneGetsToItsSpeedAndBackOnceLetGo() {
            PlaneFlightSettings settings = new();
            PlaneFlight flight = new(settings);
            Vector3 velocity = Vector3.forward * settings.Speed;
            velocity = Fly(flight, velocity, true, 2f);
            Assert.AreEqual(settings.BoostSpeed, velocity.magnitude, 0.1f);
            Assert.AreEqual(1f, settings.BoostShareAt(velocity.magnitude), 0.01f);

            velocity = Fly(flight, velocity, false, 2f);
            Assert.AreEqual(settings.Speed, velocity.magnitude, 0.1f);
        }

        [Test]
        public void WhenThePlaneTurnsRight_ThenTheCameraIsLeftBehindOnTheLeft() {
            PlaneViewFollowSettings settings = new();
            PlaneViewFollow follow = new(settings, Vector3.forward * 40f);
            for (float time = 0f; time < 0.8f; time += STEP)
                follow.Step(Quaternion.Euler(0f, 75f * time, 0f) * Vector3.forward * 40f, 0f, STEP);

            Assert.Less(follow.Offset.x, -1f);
            Assert.LessOrEqual(follow.Offset.magnitude, settings.MostMetres + 0.01f);

            for (float time = 0f; time < 3f; time += STEP)
                follow.Step(Vector3.right * 40f, 0f, STEP);
            Assert.Less(follow.Offset.magnitude, 0.05f);
        }

        [Test]
        public void WhenTheViewIsThrownToTheOtherSide_ThenTheNoseSwingsOverSmoothlyAndStopsThere() {
            PlaneFlightSettings settings = new();
            PlaneFlight flight = new(settings);
            Quaternion rotation = Quaternion.identity;
            for (float time = 0f; time < 1f; time += STEP)
                rotation = flight.Turn(rotation, Quaternion.Euler(0f, 80f, 0f), 0f, STEP);

            float yaw = rotation.eulerAngles.y;
            Quaternion view = Quaternion.Euler(0f, yaw - 60f, 0f);
            float speed = float.NaN;
            float farthest = 0f;
            for (float time = 0f; time < 5f; time += STEP) {
                Vector3 before = rotation * Vector3.forward;
                rotation = flight.Turn(rotation, view, 0f, STEP);
                float next = Vector3.SignedAngle(before, rotation * Vector3.forward, Vector3.up) / STEP;
                if (float.IsNaN(speed) == false)
                    Assert.LessOrEqual(Mathf.Abs(next - speed), settings.TurnChangePerSecond * STEP + 1f);

                speed = next;
                farthest = Mathf.Min(farthest, Mathf.DeltaAngle(yaw, rotation.eulerAngles.y));
            }

            Assert.AreEqual(-60f, Mathf.DeltaAngle(yaw, rotation.eulerAngles.y), 1f);
            Assert.GreaterOrEqual(farthest, -61f);
        }

        [Test]
        public void WhenTheBoostShakeIsHeld_ThenTheViewShakesUntilItIsLetGo() {
            PlaneViewShake shake = new();
            shake.Hold(2f, 1f);
            float most = 0f;
            for (float time = 0f; time < 3f; time += STEP) {
                shake.Step(STEP);
                most = Mathf.Max(most, Mathf.Abs(shake.Degrees));
            }

            Assert.Greater(most, 0.3f);
            shake.Hold(0f, 0f);
            Assert.AreEqual(0f, shake.Degrees);
            Assert.AreEqual(Vector3.zero, shake.Offset);
        }

        [Test]
        public void TheTurnRate_IsAroundThePlanesOwnAxes() {
            PlaneTurnRate rate = new();
            Quaternion rotation = Quaternion.Euler(20f, 130f, 40f);
            for (int i = 0; i < 100; i++) {
                rate.Step(rotation, STEP);
                rotation *= Quaternion.Euler(0f, 0f, 90f * STEP);
            }

            Assert.AreEqual(90f, rate.Degrees.z, 1f);
            Assert.AreEqual(0f, new Vector2(rate.Degrees.x, rate.Degrees.y).magnitude, 1f);
        }

        // Rolling to the left, the left aileron goes up and the right one down; nose up, both elevators go up.
        [Test]
        public void TheFlaps_GoTheRightWay() {
            GameObject plane = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PLANE));
            try {
                Assert.Greater(Lift(plane, "AileronMinusY", 1, Vector3.forward), 0.1f);
                Assert.Less(Lift(plane, "AileronPlusY", 0, Vector3.forward), -0.1f);
                Assert.Greater(Lift(plane, "ElevatorPlusY", 2, Vector3.left), 0.1f);
                Assert.Greater(Lift(plane, "ElevatorMinusY", 3, Vector3.left), 0.1f);
            }
            finally {
                Object.DestroyImmediate(plane);
            }
        }

        [Test]
        public void TheHull_IsWiderThanItIsHigh() {
            Vector2 hull = new(10f, 3f);
            Assert.AreEqual(10f, PlaneNearMiss.HullAt(Vector2.right, hull), 0.001f);
            Assert.AreEqual(3f, PlaneNearMiss.HullAt(Vector2.up, hull), 0.001f);
        }

        // How far the middle of the flap moves up in this turn.
        private static float Lift(GameObject plane, string flap, int index, Vector3 turn) {
            SerializedProperty answer = new SerializedObject(plane.GetComponent<PlaneFlightLook>())
                .FindProperty("_flaps").GetArrayElementAtIndex(index).FindPropertyRelative("_answer");
            Transform pivot = null;
            foreach (Transform part in plane.GetComponentsInChildren<Transform>())
                if (part.name == flap + "Hinge")
                    pivot = part;

            Renderer seen = pivot.GetComponentInChildren<Renderer>();
            Vector3 middle = pivot.InverseTransformPoint(seen.bounds.center);
            float before = pivot.TransformPoint(middle).y;
            pivot.localRotation *= Quaternion.Euler(PlaneFlap.Degrees(turn, answer.vector3Value, 28f), 0f, 0f);
            return pivot.TransformPoint(middle).y - before;
        }

        private static Vector3 Fly(PlaneFlight flight, Vector3 velocity, bool isBoosting, float seconds) {
            for (float time = 0f; time < seconds; time += STEP) {
                flight.Boost(isBoosting, STEP);
                velocity = flight.Drive(velocity, Quaternion.identity, STEP);
            }

            return velocity;
        }
    }
}
