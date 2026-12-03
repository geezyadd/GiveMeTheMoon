using System.Collections.Generic;
using Features.PoiEyeModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PoiEyeModule.Editor.Tests {
    // The eye over a bridge from z 10 to 50 between a start pad (z 0..10) and a finish (z 50..62), the eye at z 64.
    // Green 3 s, yellow 1.5 s, red 2 s, so red runs from 4.5 s to 6.5 s and its circles go down at 4.8 s.
    public sealed class PoiEyeGameTests {
        private const float STEP = 0.02f;
        private const double RED_STARTS = 4.5;
        private const double CIRCLES_AT = 4.8;
        private const double RED_ENDS = 6.5;
        private const string HOST = "host";
        private const string FRIEND = "friend";

        private static readonly Vector3 _eye = new(0f, 9f, 64f);
        private static readonly PoiEyeSignalTimes _times = new(3f, 3f, 1.5f, 2f, 2f, 5f);
        private static readonly PoiEyeSettings _settings = new(0.3f, 1f, 0.25f, 200f, 1f, 4f);

        private readonly List<PoiEyeWalker> _walkers = new();
        private readonly List<PoiEyeHit> _hits = new();
        private readonly List<string> _shots = new();
        private PoiEyeGame _game;
        private double _now;

        [SetUp]
        public void SetUp() {
            _game = new PoiEyeGame(_settings, _times, new System.Random(1));
            _now = 0;
            _hits.Clear();
            _shots.Clear();
            _walkers.Clear();
        }

        [Test]
        public void TheEyeSleepsUntilSomeoneIsOnThePath() {
            Place(HOST, 5f, onPath: false);
            RunUntil(10);
            Assert.AreEqual(PoiEyeSignal.Asleep, _game.Signal);

            Place(HOST, 5f);
            RunUntil(10.1);

            Assert.AreEqual(PoiEyeSignal.Green, _game.Signal);
        }

        [Test]
        public void TheSignalsGoGreenYellowRedAndGreenAgain() {
            Place(HOST, 5f);

            RunUntil(2.9);
            Assert.AreEqual(PoiEyeSignal.Green, _game.Signal);
            RunUntil(3.1);
            Assert.AreEqual(PoiEyeSignal.Yellow, _game.Signal);
            RunUntil(4.4);
            Assert.AreEqual(PoiEyeSignal.Yellow, _game.Signal);
            RunUntil(4.6);
            Assert.AreEqual(PoiEyeSignal.Red, _game.Signal);
            RunUntil(6.6);
            Assert.AreEqual(PoiEyeSignal.Green, _game.Signal);
        }

        [Test]
        public void GreenAndRedLastARandomTimeWithinTheirBounds() {
            PoiEyeSignalCycle cycle = new(new PoiEyeSignalTimes(3f, 6f, 1.5f, 2f, 3f, 5f), new System.Random(7));
            double now = 0;
            cycle.Tick(now, true);
            for (int i = 0; i < 60; i++) {
                double length = cycle.EndsAt - cycle.StartedAt;
                if (cycle.Signal == PoiEyeSignal.Green)
                    Assert.That(length, Is.InRange(3.0, 6.0));
                else if (cycle.Signal == PoiEyeSignal.Red)
                    Assert.That(length, Is.InRange(2.0, 3.0));
                else
                    Assert.AreEqual(1.5, length, 1e-6);

                now = cycle.EndsAt;
                cycle.Tick(now, true);
            }
        }

        [Test]
        public void WithNobodyOnThePathForFiveSecondsTheEyeFallsAsleep() {
            Place(HOST, 5f);
            RunUntil(1);
            Place(HOST, 5f, onPath: false);

            RunUntil(5.9);
            Assert.AreNotEqual(PoiEyeSignal.Asleep, _game.Signal);
            RunUntil(6.1);

            Assert.AreEqual(PoiEyeSignal.Asleep, _game.Signal);
        }

        [Test]
        public void APlayerOnTheBridgeKeepsTheEyeAwake() {
            Place(HOST, 20f);

            RunUntil(30);

            Assert.AreNotEqual(PoiEyeSignal.Asleep, _game.Signal);
        }

        [Test]
        public void CirclesGoDownOnlyAMomentAfterRedBegins() {
            Place(HOST, 20f);

            RunUntil(CIRCLES_AT - 0.05);
            Assert.AreEqual(PoiEyeSignal.Red, _game.Signal);
            Assert.AreEqual(0, _game.Circles.Count);
            RunUntil(CIRCLES_AT + 0.05);

            Assert.AreEqual(1, _game.Circles.Count);
            Assert.AreEqual(HOST, _game.Circles[0].PlayerId);
        }

        [Test]
        public void OnlyMarkedPlayersStandingOnTheBridgeOrFinishGetACircle() {
            Place("start", 5f);
            Place("bridge", 20f);
            Place("finish", 55f);
            Place("lying", 30f, isKnockedDown: true);
            Place("unmarked", 40f, hasMark: false);

            RunUntil(CIRCLES_AT + 0.05);

            Assert.That(CircleOwners(), Is.EquivalentTo(new[] { "bridge", "finish" }));
        }

        [Test]
        public void AJumperGetsTheCircleRightUnderThem() {
            Place(HOST, 20f, x: 2f, height: 3.5f);

            RunUntil(CIRCLES_AT + 0.05);

            Assert.AreEqual(new Vector2(2f, 20f), _game.Circles[0].Center);
        }

        [Test]
        public void AMarkGainedDuringRedWaitsForTheNextRed() {
            Place(HOST, 5f, hasMark: false);
            RunUntil(RED_STARTS + 0.1);
            Place(HOST, 5f);
            RunUntil(RED_STARTS + 0.2);
            Place(HOST, 12f);

            RunUntil(RED_ENDS - 0.1);

            Assert.AreEqual(0, _game.Circles.Count);
            Assert.AreEqual(0, _shots.Count);
        }

        [Test]
        public void AReportOfLeavingTheCircleChoosesAShot() {
            Place(HOST, 20f);
            RunUntil(CIRCLES_AT + 0.05);

            Place(HOST, 21.3f);
            _game.ReportMoved(HOST);
            RunUntil(CIRCLES_AT + 0.1);

            Assert.AreEqual(new[] { HOST }, _shots);
            Assert.AreEqual(HOST, _game.LookTargetId);
        }

        [Test]
        public void AKnockedDownPlayerWhoLeavesTheCircleIsShotToo() {
            Place(HOST, 20f);
            RunUntil(CIRCLES_AT + 0.05);

            Place(HOST, 23f, isKnockedDown: true);
            _game.ReportMoved(HOST);
            RunUntil(CIRCLES_AT + 0.1);

            Assert.AreEqual(new[] { HOST }, _shots);
        }

        [Test]
        public void OnlyOneShotPerPlayerInOneRed() {
            Place(HOST, 20f);
            RunUntil(CIRCLES_AT + 0.05);

            Place(HOST, 23f);
            _game.ReportMoved(HOST);
            RunUntil(CIRCLES_AT + 0.6);
            Place(HOST, 30f);
            _game.ReportMoved(HOST);
            RunUntil(RED_ENDS - 0.05);

            Assert.AreEqual(1, _shots.Count);
        }

        [Test]
        public void TheShotLandsEvenIfThePlayerStepsBackAndGreenBegins() {
            Place(HOST, 20f);
            RunUntil(RED_ENDS - 0.1);

            Place(HOST, 23f);
            _game.ReportMoved(HOST);
            RunUntil(RED_ENDS - 0.08);
            Place(HOST, 20f);
            RunUntil(RED_ENDS + 0.5);

            Assert.AreEqual(PoiEyeSignal.Green, _game.Signal);
            Assert.AreEqual(1, _hits.Count);
        }

        [Test]
        public void TheShotFlashesThenFliesFastAndBlowsUpInFrontOfThePlayerOnTheEyesSide() {
            Place(HOST, 20f);
            RunUntil(CIRCLES_AT + 0.05);
            Place(HOST, 23f);
            _game.ReportMoved(HOST);
            RunUntil(CIRCLES_AT + 0.1);
            double chosenAt = _now;

            RunUntil(chosenAt + _settings.FlashSeconds + 0.1);
            Assert.AreEqual(0, _hits.Count);
            RunUntil(chosenAt + _settings.FlashSeconds + 0.3);

            Assert.AreEqual(1, _hits.Count);
            Assert.AreEqual(HOST, _hits[0].TargetId);
            Assert.AreEqual(24f, _hits[0].Center.z, 1e-3f);
            Assert.AreEqual(0f, _hits[0].Center.x, 1e-3f);
        }

        [Test]
        public void ATargetWhoLeftLeavesTheBlastAtTheirLastPlace() {
            Place(HOST, 20f);
            RunUntil(CIRCLES_AT + 0.05);
            Place(HOST, 23f);
            _game.ReportMoved(HOST);
            RunUntil(CIRCLES_AT + 0.1);

            _walkers.Clear();
            RunUntil(CIRCLES_AT + 1);

            Assert.AreEqual(1, _hits.Count);
            Assert.AreEqual(24f, _hits[0].Center.z, 1e-3f);
        }

        [Test]
        public void TheEyesOwnBlastStartsNoShotAtANeighbourItPushes() {
            Place(HOST, 20f);
            Place(FRIEND, 22f, x: 1f);
            RunUntil(CIRCLES_AT + 0.05);
            Place(HOST, 23f);
            _game.ReportMoved(HOST);
            RunUntil(CIRCLES_AT + 0.6);
            Assert.AreEqual(1, _hits.Count);

            Place(FRIEND, 26f, x: 4f);
            _game.ReportMoved(FRIEND);
            RunUntil(RED_ENDS - 0.05);

            Assert.AreEqual(new[] { HOST }, _shots);
        }

        [Test]
        public void AFriendsPushOutOfTheCircleStartsAShot() {
            Place(HOST, 20f);
            Place(FRIEND, 20f, x: 2f);
            RunUntil(CIRCLES_AT + 0.05);

            Place(FRIEND, 20f, x: 5f);
            _game.ReportMoved(FRIEND);
            RunUntil(CIRCLES_AT + 0.1);

            Assert.AreEqual(new[] { FRIEND }, _shots);
        }

        [Test]
        public void AReportWithoutACircleStartsNoShot() {
            Place(HOST, 20f);
            RunUntil(RED_STARTS - 0.5);
            _game.ReportMoved(HOST);
            RunUntil(RED_STARTS + 0.1);
            _game.ReportMoved(HOST);
            RunUntil(RED_STARTS + 0.2);

            Assert.AreEqual(0, _shots.Count);
        }

        [Test]
        public void AnUnmarkedPlayerOnTheBridgeIsAimedAtForASecondThenShot() {
            Place(HOST, 20f, hasMark: false);
            RunUntil(0.5);
            Assert.AreEqual(HOST, _game.AimTargetId);
            Assert.AreEqual(0, _shots.Count);

            RunUntil(1.1);

            Assert.AreEqual(new[] { HOST }, _shots);
        }

        [Test]
        public void LeavingTheBridgeWithinTheAimMeansNoShot() {
            Place(HOST, 20f, hasMark: false);
            RunUntil(0.6);

            Place(HOST, 5f, hasMark: false);
            RunUntil(3);

            Assert.AreEqual(0, _shots.Count);
            Assert.AreEqual(string.Empty, _game.AimTargetId);
        }

        [Test]
        public void UnmarkedPlayersAreShotInTurn() {
            Place(HOST, 20f, hasMark: false);
            RunUntil(0.1);
            Place(FRIEND, 30f, hasMark: false);

            RunUntil(1.1);
            Assert.AreEqual(new[] { HOST }, _shots);
            Assert.AreEqual(FRIEND, _game.AimTargetId);
            RunUntil(2.2);

            Assert.AreEqual(new[] { HOST, FRIEND }, _shots);
        }

        [Test]
        public void AnUnmarkedPlayerLyingOnTheBridgeIsAimedAtOnlyOnceUp() {
            Place(HOST, 20f, hasMark: false, isKnockedDown: true);
            RunUntil(3);
            Assert.AreEqual(0, _shots.Count);
            Assert.AreEqual(string.Empty, _game.AimTargetId);

            Place(HOST, 20f, hasMark: false);
            RunUntil(3.9);
            Assert.AreEqual(0, _shots.Count);
            RunUntil(4.1);

            Assert.AreEqual(1, _shots.Count);
        }

        [Test]
        public void AnAimAtAPlayerWhoGoesDownStops() {
            Place(HOST, 20f, hasMark: false);
            RunUntil(0.5);

            Place(HOST, 20f, hasMark: false, isKnockedDown: true);
            RunUntil(2);

            Assert.AreEqual(0, _shots.Count);
        }

        [Test]
        public void AfterThePointIsPassedTheEyeSleepsForGoodAndNeverShoots() {
            Place(HOST, 20f);
            RunUntil(CIRCLES_AT + 0.05);
            Assert.AreEqual(1, _game.Circles.Count);

            _game.Finish();
            Place(HOST, 25f);
            Place(FRIEND, 30f, hasMark: false);
            RunUntil(30);

            Assert.AreEqual(PoiEyeSignal.Finished, _game.Signal);
            Assert.AreEqual(0, _game.Circles.Count);
            Assert.AreEqual(0, _shots.Count);
            Assert.AreEqual(string.Empty, _game.AimTargetId);
        }

        private void Place(string id, float z, float x = 0f, float height = 1.4f, bool hasMark = true, bool isKnockedDown = false, bool onPath = true) {
            _walkers.RemoveAll(walker => walker.Id == id);
            bool isOnPath = onPath && z >= 0f && z <= 62f;
            _walkers.Add(new PoiEyeWalker(id, true, isKnockedDown, hasMark, isOnPath, isOnPath && z >= 10f, new Vector3(x, height, z)));
        }

        private void RunUntil(double until) {
            while (_now < until) {
                _now += STEP;
                _game.Tick(_now, STEP, _eye, _walkers);
                foreach (PoiEyeShot shot in _game.NewShots)
                    _shots.Add(shot.TargetId);

                _hits.AddRange(_game.Hits);
            }
        }

        private List<string> CircleOwners() {
            List<string> owners = new();
            foreach (PoiEyeCircle circle in _game.Circles)
                owners.Add(circle.PlayerId);

            return owners;
        }
    }
}
