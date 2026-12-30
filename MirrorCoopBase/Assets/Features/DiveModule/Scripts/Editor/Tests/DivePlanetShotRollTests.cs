using System.Collections.Generic;
using Features.DiveModule.Planet;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DivePlanetShotRollTests {
        [Test]
        public void ShotsComeInOrderAndInsideThePlanet() {
            DivePlanetBurst[] bursts = { JsonUtility.FromJson<DivePlanetBurst>("{\"_count\":6,\"_depth\":{\"x\":0.2,\"y\":0.9},\"_delay\":{\"x\":0.1,\"y\":0.8}}"), new() };
            List<DivePlanetShot> shots = DivePlanetShotRoll.Roll(bursts, Vector3.back, 10f, new System.Random(3));

            Assert.AreEqual(7, shots.Count);
            for (int i = 0; i < shots.Count; i++) {
                Assert.LessOrEqual(shots[i].Offset.magnitude, 1.001f);
                if (i > 0)
                    Assert.GreaterOrEqual(shots[i].Delay, shots[i - 1].Delay);
            }
        }
    }
}
