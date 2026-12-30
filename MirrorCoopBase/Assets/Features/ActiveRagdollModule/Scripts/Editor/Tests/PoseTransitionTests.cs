using NUnit.Framework;
using UnityEngine;

namespace Features.ActiveRagdollModule.Editor.Tests {
    public sealed class PoseTransitionTests {
        private const float Step = 0.02f;
        private const float Seconds = 0.4f;

        private GameObject _bone;
        private RagdollLimb[] _limbs;
        private PoseTransition _transition;

        [SetUp]
        public void SetUp() {
            _bone = new GameObject("Bone");
            _limbs = new[] { _bone.AddComponent<RagdollLimb>() };
            _transition = new PoseTransition();
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_bone);

        [Test]
        public void WhenNothingChanges_ThenPoseIsLeftAsItIs() {
            Show(10f);
            Assert.AreEqual(40f, Show(40f), 0.01f);
        }

        [Test]
        public void WhenPoseJumps_ThenItGoesOverWithNoJumpAndGetsThere() {
            Show(0f);
            _transition.Begin(Seconds);
            float last = 0f;
            for (float t = 0f; t < Seconds * 2f; t += Step) {
                float shown = Show(120f);
                Assert.Less(Mathf.Abs(shown - last), 16f);
                last = shown;
            }

            Assert.AreEqual(120f, last, 0.5f);
            Assert.IsFalse(_transition.IsOn);
        }

        [Test]
        public void WhenTurningPoseStops_ThenBodySlowsDownInsteadOfStopping() {
            for (int i = 0; i <= 5; i++)
                Show(i * 6f);

            _transition.Begin(Seconds);
            float first = Show(30f);
            Assert.AreEqual(36f, first, 0.5f);
            float last = first;
            for (float t = 0f; t < Seconds * 2f; t += Step)
                last = Show(30f);

            Assert.AreEqual(30f, last, 0.5f);
        }

        // A limb with no joint is a root: its world rotation counts.
        private float Show(float degrees) {
            _bone.transform.rotation = Quaternion.AngleAxis(degrees, Vector3.right);
            _transition.Apply(_limbs, Step);
            return Vector3.SignedAngle(Vector3.up, _bone.transform.up, Vector3.right);
        }
    }
}
