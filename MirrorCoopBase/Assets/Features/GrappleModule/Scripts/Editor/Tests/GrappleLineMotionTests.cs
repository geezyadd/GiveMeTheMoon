using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleLineMotionTests {
        // The rope had never shaken before its first hook: an endless time since the last shake made its points NaN.
        [Test]
        public void FirstThrowHasNoShakeAndFinitePoints() {
            GrappleConfiguration configuration = ScriptableObject.CreateInstance<GrappleConfiguration>();
            try {
                var motion = new GrappleLineMotion(configuration);
                motion.Hook(1f);
                motion.Advance(1.01f, 0f, 100f, false);

                Vector3 point = GrappleLineShape.Point(Vector3.zero, Vector3.forward * 100f, 0.4f, Vector3.down, motion.Sag,
                    Vector3.right, motion.Wave, 3, motion.WavePhase);

                Assert.AreEqual(0f, motion.Wave);
                Assert.IsTrue(float.IsFinite(point.x) && float.IsFinite(point.y) && float.IsFinite(point.z), point.ToString());
            } finally {
                Object.DestroyImmediate(configuration);
            }
        }
    }
}
