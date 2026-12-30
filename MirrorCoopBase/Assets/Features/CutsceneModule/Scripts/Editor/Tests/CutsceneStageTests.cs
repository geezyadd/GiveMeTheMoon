using System;
using Features.AudioModule;
using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts.Models;
using Features.MvpModule;
using NUnit.Framework;
using UnityEngine;

namespace Features.CutsceneModule.Editor.Tests {
    public sealed class CutsceneStageTests {
        private readonly object _cutscene = new();
        private CinematicCameraModel _camera;
        private PlayerControlBlockModel _controlBlock;
        private HudVisibilityModel _hud;
        private MusicMuteModel _musicMute;
        private CutsceneStage _stage;

        [SetUp]
        public void SetUp() {
            _camera = new CinematicCameraModel();
            _controlBlock = new PlayerControlBlockModel();
            _hud = new HudVisibilityModel();
            _musicMute = new MusicMuteModel();
            _stage = new CutsceneStage(_camera, _controlBlock, _hud, new CharacterMovableModel(), _musicMute);
        }

        [Test]
        public void Cutscene_TakesTheScreen_AndGivesItBack() {
            _stage.Begin(_cutscene);
            _stage.Show(_cutscene, new CutsceneFrame(Pose.identity, 50f, 1f, 0f, 0f));
            Assert.That(_controlBlock.IsBlocked && _hud.IsHidden && _camera.IsActive && _musicMute.IsQuiet, Is.True);

            _stage.End(_cutscene);
            Assert.That(_controlBlock.IsBlocked || _hud.IsHidden || _camera.IsActive || _musicMute.IsQuiet || _stage.IsTaken,
                Is.False);
        }

        [Test]
        public void Frame_SaysWhetherThePlayersLookIsKept() {
            _stage.Begin(_cutscene);
            _stage.Show(_cutscene, new CutsceneFrame(Pose.identity, 50f, 0.5f));
            Assert.That(_camera.KeepsLook, Is.True);

            _stage.Show(_cutscene, new CutsceneFrame(Pose.identity, 50f, 1f, 90f, 10f));
            Assert.That(_camera.KeepsLook, Is.False);
        }

        [Test]
        public void SecondCutscene_CannotBegin_NorEndTheFirst() {
            object other = new();
            _stage.Begin(_cutscene);

            Assert.Throws<InvalidOperationException>(() => _stage.Begin(other));
            _stage.End(other);
            Assert.That(_stage.IsTaken, Is.True);
        }

        [TestCase(-1f, 1f)]
        [TestCase(0f, 1f)]
        [TestCase(1f, 0.5f)]
        [TestCase(2f, 0f)]
        [TestCase(5f, 0f)]
        public void HandOver_GlidesFromTheShotToThePlayer(float seconds, float weight) =>
            Assert.That(CutsceneHandOver.Weight(seconds, 2f), Is.EqualTo(weight).Within(0.001f));

        [Test]
        public void CameraMove_GoesFromItsStartToItsEnd_InItsSpace() {
            var move = new CutsceneCameraMove {
                From = new Vector3(0f, 2f, -10f), To = new Vector3(0f, 2f, -5f), LookFrom = Vector3.up * 2f,
                LookTo = Vector3.up * 2f, Seconds = 4f, FieldOfView = 50f
            };
            var space = new Pose(new Vector3(100f, 0f, 0f), Quaternion.Euler(0f, 90f, 0f));

            Assert.That(Vector3.Distance(move.At(space, 0f).position, new Vector3(90f, 2f, 0f)), Is.LessThan(0.001f));
            Assert.That(Vector3.Distance(move.At(space, 9f).position, new Vector3(95f, 2f, 0f)), Is.LessThan(0.001f));
            Assert.That(Vector3.Angle(move.At(space, 2f).forward, Vector3.right), Is.LessThan(0.01f));
        }
    }
}
