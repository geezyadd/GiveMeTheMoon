using Features.MeteorModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.MeteorModule.Editor.Tests {
    public sealed class MeteorShowerTests {
        private const float LIFE = 4f;

        private static MeteorShower Create() =>
            new(1, Vector3.up, 0d, new[] {
                new MeteorLaunch(Vector3.zero, Vector3.forward * 10f, 1d, MeteorSize.Small),
                new MeteorLaunch(Vector3.zero, Vector3.forward * 10f, 2d, MeteorSize.Large)
            });

        [Test]
        public void ASmallMeteor_BreaksFromOneHit() {
            MeteorShower shower = Create();
            shower.SetHealth(0, 1f);

            Assert.That(shower.TakeDamage(0, 12f), Is.True);
        }

        [Test]
        public void ALargeMeteor_TakesSeveralHits() {
            MeteorShower shower = Create();
            shower.SetHealth(1, 60f);

            Assert.That(shower.TakeDamage(1, 25f), Is.False);
            Assert.That(shower.TakeDamage(1, 25f), Is.False);
            Assert.That(shower.TakeDamage(1, 25f), Is.True);
        }

        [Test]
        public void AMeteor_FliesOnlyBetweenItsLaunchAndItsEnd() {
            MeteorShower shower = Create();

            Assert.That(shower.IsFlying(0, 0.5d, LIFE), Is.False);
            Assert.That(shower.IsFlying(0, 2d, LIFE), Is.True);
            Assert.That(shower.IsFlying(0, 5.5d, LIFE), Is.False);

            shower.End(1);
            Assert.That(shower.IsFlying(1, 3d, LIFE), Is.False);
        }

        [Test]
        public void AShower_IsDoneWhenEveryMeteorIsOverOrFlownPast() {
            MeteorShower shower = Create();
            Assert.That(shower.IsDone(3d, LIFE), Is.False);

            shower.End(1);
            Assert.That(shower.IsDone(5.5d, LIFE), Is.True);
        }

        [Test]
        public void AWorldShift_MovesTheLines() {
            MeteorShower shower = Create();
            shower.Shift(new Vector3(100f, 0f, 0f));

            Assert.That(shower.Meteors[0].PositionAt(2d), Is.EqualTo(new Vector3(100f, 0f, 10f)));
        }
    }
}
