using System.Linq;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.HintModule.Contracts;
using NUnit.Framework;
using UnityEditor;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneSkillTests {
        private const float STEP = 0.02f;

        private PlaneSkillSettings _settings;
        private PlaneBoostTank _boost;

        [SetUp]
        public void SetUp() {
            _settings = new PlaneSkillSettings();
            _boost = new PlaneBoostTank(_settings);
        }

        [Test]
        public void WhenTheBoostIsHeld_ThenItLastsAsLongAsItWasBoughtFor() {
            _boost.Fill(2f);

            Assert.AreEqual(2f, Hold(true, 5f), 0.05f);
            Assert.AreEqual(0f, _boost.Share);
        }

        [Test]
        public void WhenTheBoostIsLetGo_ThenItStaysForAMomentAndThenSlowlyComesBack() {
            _boost.Fill(4f);
            Hold(true, 2f);
            float left = _boost.Share;

            Hold(false, _settings.BoostBackAfterSeconds * 0.8f);
            Assert.AreEqual(left, _boost.Share);

            Hold(false, 2f);
            Assert.Greater(_boost.Share, left);
            Assert.Less(_boost.Share, 1f);

            Hold(false, 60f);
            Assert.AreEqual(1f, _boost.Share, 0.001f);
        }

        [Test]
        public void WhenTheBoostRunsDryWhileHeld_ThenItGoesAgainOnlyAfterItWasLetGo() {
            _boost.Fill(1f);
            Hold(true, 2f);

            Assert.AreEqual(0f, Hold(true, 5f));

            Hold(false, 3f);
            Assert.Greater(Hold(true, 5f), 0f);
        }

        [Test]
        public void WhenThereIsNoBoost_ThenHoldingDoesNothing() {
            _boost.Fill(0f);

            Assert.IsFalse(_boost.IsThere);
            Assert.AreEqual(0f, Hold(true, 1f));
        }

        [Test]
        public void WhenTheRideIsCounted_ThenTheTimeRunsFromTheCabinAndTheCooldownFromTheEnd() {
            PlaneRide ride = new() { StartTime = 100d, FlightSeconds = 20f };
            Assert.AreEqual(123d, PlaneRideRule.TimeUpAt(ride, 3f), 0.001d);
            Assert.AreEqual(0d, PlaneRideRule.ReadyAt(ride, 30f));

            ride.EndTime = 123d;
            Assert.AreEqual(153d, PlaneRideRule.ReadyAt(ride, 30f), 0.001d);
        }

        [Test]
        public void WhenThePlaneLacksSomething_ThenItsKeyIsNotHinted() {
            CollectionAssert.DoesNotContain(PlaneHints.ListOf(true, false, false), HintType.PlaneRockets);
            CollectionAssert.DoesNotContain(PlaneHints.ListOf(true, false, false), HintType.PlaneBoost);
            CollectionAssert.Contains(PlaneHints.ListOf(true, true, true), HintType.PlaneRockets);
            CollectionAssert.Contains(PlaneHints.ListOf(true, true, true), HintType.PlaneBoost);
            CollectionAssert.AreEqual(new[] { HintType.PlaneLeave }, PlaneHints.ListOf(false, true, true));
        }

        [Test]
        public void ThePlaneIsBoughtWithTheGunAloneAndHasAPlaceForEveryRocket() {
            PlaneConfiguration plane = AddressableConfigurationLoader.Load<PlaneConfiguration>(Address.Configurations.PlaneConfiguration_Default);

            Assert.IsNotNull(plane.Skill.Icon);
            Assert.AreEqual(0f, plane.Skill.TimeUpgrade.Levels[0].Value);
            Assert.Greater(plane.Skill.TimeUpgrade.Levels[1].Value, 0f);
            Assert.AreEqual(0f, plane.Skill.BoostUpgrade.Levels[0].Value);
            Assert.AreEqual(0f, plane.Rockets.CountUpgrade.Levels[0].Value);
            Assert.Greater(plane.Rockets.DamageUpgrade.Levels[0].Value, 0f);

            int places = new SerializedObject(plane.VehiclePrefab.Arms.RocketRack).FindProperty("_rockets").arraySize;
            Assert.AreEqual(plane.Rockets.CountUpgrade.Levels.Last().Value, places);
        }

        // How long it boosted, seconds.
        private float Hold(bool isHeld, float seconds) {
            float boosted = 0f;
            for (float passed = 0f; passed < seconds; passed += STEP)
                if (_boost.Step(isHeld, STEP))
                    boosted += STEP;

            return boosted;
        }
    }
}
