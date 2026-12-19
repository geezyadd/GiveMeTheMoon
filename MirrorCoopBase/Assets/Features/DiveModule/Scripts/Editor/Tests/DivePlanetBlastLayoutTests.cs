using Features.DiveModule.Planet;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DivePlanetBlastLayoutTests {
        private const int COUNT = 7;
        private const int SEEDS = 50;
        private const float MAX = 60f;
        private const float GAP = 14f;
        private static readonly Vector3 _toViewer = new(0f, -220f, -900f);

        [Test]
        public void EveryBlastIsOnTheSeenSide() {
            for (int seed = 0; seed < SEEDS; seed++)
                foreach (Vector3 direction in Build(seed)) {
                    Assert.AreEqual(1f, direction.magnitude, 0.001f);
                    Assert.LessOrEqual(Vector3.Angle(direction, _toViewer), MAX + 0.1f);
                }
        }

        [Test]
        public void BlastsKeepTheGap() {
            for (int seed = 0; seed < SEEDS; seed++) {
                Vector3[] directions = Build(seed);
                for (int i = 0; i < COUNT; i++)
                    for (int j = 0; j < i; j++)
                        Assert.GreaterOrEqual(Vector3.Angle(directions[i], directions[j]), GAP - 0.1f);
            }
        }

        private static Vector3[] Build(int seed) =>
            DivePlanetBlastLayout.Directions(COUNT, _toViewer, MAX, GAP, new System.Random(seed));
    }
}
