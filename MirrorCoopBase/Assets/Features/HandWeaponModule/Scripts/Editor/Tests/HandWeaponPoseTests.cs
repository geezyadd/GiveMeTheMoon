using Features.HandWeaponModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.HandWeaponModule.Editor.Tests {
    // The weapon in the hand: its grip lands in the palm and its barrel points along the aim, wherever the arm point is;
    // rolled, it turns round its barrel, and a hand on the rolled grip keeps the muzzle put; the roll follows a tilted body, eases back to upright
    // for a body upside down and does not spin when aimed along the up of a body flying head first.
    public sealed class HandWeaponPoseTests {
        private const float TOLERANCE = 1e-4f;

        private static readonly Vector3 _gripOffset = new Vector3(0f, -0.06f, -0.03f);
        private static readonly Vector3 _muzzleOffset = new Vector3(0f, 0.05f, 0.3f);
        private static readonly Vector3 _palm = new Vector3(1.4f, 1.1f, 1.2f);

        private readonly HandWeaponPose _pose = new HandWeaponPose();

        [Test]
        public void WhenSwungWithNegativePitch_ThenTheReachGoesUp() =>
            Assert.Greater(_pose.Pitched(Vector3.forward, -60f).y, 0.8f);

        [Test]
        public void WhenSwungWithPositivePitch_ThenTheReachGoesDown() =>
            Assert.Less(_pose.Pitched(Vector3.forward, 40f).y, -0.6f);

        [Test]
        public void WhenSwungSideways_ThenTheReachKeepsItsHeading() {
            Vector3 pitched = _pose.Pitched(Vector3.right, 40f);
            Assert.AreEqual(0f, pitched.z, 1e-4f);
            Assert.Greater(pitched.x, 0f);
        }

        [Test]
        public void WhenLookingDownAndPitchedFurther_ThenTheReachStopsShortOfStraightDown() {
            Vector3 pitched = _pose.Pitched(new Vector3(0f, -0.7f, 0.7f).normalized, 70f);
            Assert.Greater(pitched.z, 0.1f, "The arm swung over to behind the body.");
        }

        [Test]
        public void WhenAimIsStraightUp_ThenThePitchLeavesIt() =>
            Assert.AreEqual(Vector3.up, _pose.Pitched(Vector3.up, 40f));

        private Transform _arm;

        [SetUp]
        public void SetUp() {
            _arm = new GameObject("Arm").transform;
            _arm.SetPositionAndRotation(new Vector3(1f, 1.2f, 0.7f), Quaternion.Euler(0f, 30f, 0f));
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_arm.gameObject);

        [Test]
        public void WhenPlacedAtTheGrip_ThenTheGripPointLandsInThePalm() {
            Vector3 aim = Quaternion.Euler(-10f, 45f, 0f) * Vector3.forward;

            Pose world = WorldPose(aim, 0f);

            Assert.Less(Vector3.Distance(_palm, world.position + world.rotation * _gripOffset), TOLERANCE);
        }

        [Test]
        public void WhenPlacedAtTheGrip_ThenTheBarrelPointsAlongTheAimAndStaysUpright() {
            Vector3 aim = Quaternion.Euler(-10f, 45f, 0f) * Vector3.forward;

            Pose world = WorldPose(aim, 0f);

            Assert.Less(Vector3.Angle(aim, world.rotation * Vector3.forward), TOLERANCE * 10f);
            Assert.Less(Mathf.Abs((world.rotation * Vector3.right).y), TOLERANCE);
        }

        [Test]
        public void WhenTheAimIsEmpty_ThenTheWeaponPointsAlongTheArm() {
            Pose local = _pose.AtGrip(_arm, _palm, Vector3.zero, _gripOffset, 0f);

            Assert.Less(Quaternion.Angle(Quaternion.identity, local.rotation), TOLERANCE * 10f);
        }

        [Test]
        public void WhenRolled_ThenTheWeaponTurnsRoundItsBarrelAndStillPointsAlongTheAim() {
            Vector3 aim = Quaternion.Euler(-10f, 45f, 0f) * Vector3.forward;
            Pose upright = WorldPose(aim, 0f);

            Pose rolled = WorldPose(aim, 70f);

            Assert.Less(Vector3.Angle(aim, rolled.rotation * Vector3.forward), TOLERANCE * 10f);
            Assert.AreEqual(70f, Vector3.SignedAngle(upright.rotation * Vector3.up, rolled.rotation * Vector3.up, aim), 0.01f);
        }

        [Test]
        public void WhenTheHandHoldsTheRolledGrip_ThenTheMuzzleStaysWhereTheUprightWeaponHadIt() {
            Vector3 aim = Quaternion.Euler(-10f, 45f, 0f) * Vector3.forward;
            Pose upright = WorldPose(aim, 0f);
            Vector3 rolledGrip = _pose.RolledGrip(_palm, aim, _gripOffset, _muzzleOffset, 70f);

            Pose local = _pose.AtGrip(_arm, rolledGrip, aim, _gripOffset, 70f);

            Pose rolled = new Pose(_arm.TransformPoint(local.position), _arm.rotation * local.rotation);
            Vector3 uprightMuzzle = upright.position + upright.rotation * _muzzleOffset;
            Vector3 rolledMuzzle = rolled.position + rolled.rotation * _muzzleOffset;
            Assert.Less(Vector3.Distance(uprightMuzzle, rolledMuzzle), TOLERANCE);
        }

        [Test]
        public void WhenTurnedAsTheHandHoldsIt_ThenTheGripLandsInThePalmAndTheTurnIsKept() {
            Quaternion held = Quaternion.Euler(20f, 60f, -35f);

            Pose local = _pose.AtGrip(_arm, _palm, held, _gripOffset);

            Quaternion worldRotation = _arm.rotation * local.rotation;
            Assert.Less(Quaternion.Angle(held, worldRotation), 0.01f);
            Assert.Less(Vector3.Distance(_palm, _arm.TransformPoint(local.position) + worldRotation * _gripOffset), TOLERANCE);
        }

        [Test]
        public void WhenTheBodyIsUpright_ThenThereIsNoRoll() {
            Vector3 aim = Quaternion.Euler(-10f, 45f, 0f) * Vector3.forward;

            Assert.AreEqual(0f, _pose.RollToward(aim, Quaternion.Euler(0f, 80f, 0f)), 0.01f);
        }

        [Test]
        public void WhenTheBodyIsTilted_ThenTheRollTurnsTheTopToTheBodysUp() {
            Quaternion body = Quaternion.Euler(0f, 0f, 40f);
            Vector3 aim = Vector3.forward;

            Pose world = WorldPose(aim, _pose.RollToward(aim, body));

            Assert.Less(Vector3.Angle(body * Vector3.up, world.rotation * Vector3.up), 0.01f);
        }

        [Test]
        public void WhenTheBodyIsUpsideDownToTheAim_ThenTheWeaponIsHeldTheUsualWayUp() {
            Vector3 aim = Vector3.forward;

            Assert.AreEqual(0f, _pose.RollToward(aim, Quaternion.Euler(0f, 0f, 180f)), 0.01f);
            Assert.AreEqual(30f, _pose.RollToward(aim, Quaternion.Euler(0f, 0f, 150f)), 0.01f);
            Assert.AreEqual(-30f, _pose.RollToward(aim, Quaternion.Euler(0f, 0f, -150f)), 0.01f);
        }

        [Test]
        public void WhenAimedAlongTheUpOfABodyFlyingHeadFirst_ThenTheRollDoesNotJump() {
            Quaternion body = Quaternion.FromToRotation(Vector3.up, Vector3.forward);
            Vector3 nearFlight = Quaternion.AngleAxis(-1f, Vector3.right) * Vector3.forward;
            float previous = _pose.RollToward(nearFlight, body);

            for (float degrees = 0f; degrees < 360f; degrees += 30f) {
                float roll = _pose.RollToward(Quaternion.AngleAxis(degrees, Vector3.forward) * nearFlight, body);
                Assert.Less(Mathf.Abs(Mathf.DeltaAngle(previous, roll)), 5f, $"aim turned to {degrees} degrees round the flight");
                previous = roll;
            }
        }

        private Pose WorldPose(Vector3 aim, float rollDegrees) {
            Pose local = _pose.AtGrip(_arm, _palm, aim, _gripOffset, rollDegrees);
            return new Pose(_arm.TransformPoint(local.position), _arm.rotation * local.rotation);
        }
    }
}
