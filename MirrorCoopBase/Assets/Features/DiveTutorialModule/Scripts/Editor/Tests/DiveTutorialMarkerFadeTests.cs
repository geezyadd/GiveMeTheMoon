using System;
using Features.HintModule.Contracts;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveTutorialModule.Editor.Tests {
    public sealed class DiveTutorialMarkerFadeTests {
        private const float FADE_SECONDS = 0.4f;

        private static readonly DiveTutorialMarkerTarget DEATH =
            new(DiveTutorialMarkerSource.DeathPlace, Vector3.one, Array.Empty<HintType>());
        private static readonly DiveTutorialMarkerTarget ROCK =
            new(DiveTutorialMarkerSource.TutorialRock, Vector3.up, Array.Empty<HintType>());

        private DiveTutorialMarkerFade _fade;

        [SetUp]
        public void SetUp() {
            _fade = new DiveTutorialMarkerFade();
            _fade.Step(DEATH, FADE_SECONDS, 0.02f);
        }

        [Test]
        public void TheIslandHasAMarkOfItsOwn() {
            var island = new DiveTutorialMarkerTarget(DiveTutorialMarkerSource.Island, Vector3.up, Array.Empty<HintType>());
            Assert.AreEqual(DiveTutorialMarkerIcon.Island, island.Icon);
            Assert.AreEqual(DiveTutorialMarkerIcon.Ring, ROCK.Icon);
            Assert.AreEqual(DiveTutorialMarkerIcon.Skull, DEATH.Icon);
        }

        [Test]
        public void WhenATargetAppears_ThenItIsSolidAtOnce() =>
            Assert.AreEqual(1f, _fade.Visibility);

        [Test]
        public void WhenTheTargetIsGone_ThenTheMarkerFadesWhereItWas() {
            _fade.Step(null, FADE_SECONDS, 0.1f);

            Assert.AreEqual(0.75f, _fade.Visibility, 0.001f);
            Assert.AreEqual(DEATH.Point, _fade.Shown.Point);
        }

        [Test]
        public void WhenTheFadeIsOver_ThenTheMarkerIsHidden() {
            _fade.Step(null, FADE_SECONDS, 0.5f);

            Assert.AreEqual(0f, _fade.Visibility);
        }

        [Test]
        public void WhenAnotherKindOfTargetTakesOver_ThenTheOldOneFadesFirst() {
            _fade.Step(ROCK, FADE_SECONDS, 0.1f);
            Assert.AreEqual(DiveTutorialMarkerSource.DeathPlace, _fade.Shown.Source);

            _fade.Step(ROCK, FADE_SECONDS, 0.5f);
            Assert.AreEqual(DiveTutorialMarkerSource.TutorialRock, _fade.Shown.Source);
            Assert.AreEqual(1f, _fade.Visibility);
        }
    }
}
