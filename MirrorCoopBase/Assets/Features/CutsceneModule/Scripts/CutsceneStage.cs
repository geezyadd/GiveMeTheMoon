using System;
using Features.AudioModule;
using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts.Models;
using Features.MvpModule;

namespace Features.CutsceneModule {
    // This peer's screen while a cutscene is on: the camera is the cutscene's, the player has no controls and no HUD, and
    // the session's music is quiet.
    // One cutscene at a time.
    public sealed class CutsceneStage {
        private readonly CinematicCameraModel _camera;
        private readonly PlayerControlBlockModel _controlBlock;
        private readonly HudVisibilityModel _hudVisibility;
        private readonly CharacterMovableModel _characterMovable;
        private readonly MusicMuteModel _musicMute;
        private object _cutscene;

        public CutsceneStage(CinematicCameraModel cinematicCamera, PlayerControlBlockModel controlBlock,
                             HudVisibilityModel hudVisibility, CharacterMovableModel characterMovable,
                             MusicMuteModel musicMute) {
            _camera = cinematicCamera;
            _controlBlock = controlBlock;
            _hudVisibility = hudVisibility;
            _characterMovable = characterMovable;
            _musicMute = musicMute;
        }

        public bool IsTaken => _cutscene != null;

        public void Begin(object cutscene) {
            if (IsTaken)
                throw new InvalidOperationException($"{cutscene} cannot begin: {_cutscene} is still on.");

            _cutscene = cutscene;
            _controlBlock.Request(this);
            _hudVisibility.SetHidden(this, true);
            _musicMute.HoldQuiet(this);
        }

        public void Show(object cutscene, CutsceneFrame frame) {
            if (_cutscene != cutscene)
                throw new InvalidOperationException($"{cutscene} is not on.");

            _camera.Position = frame.Camera.position;
            _camera.Rotation = frame.Camera.rotation;
            _camera.FieldOfView = frame.FieldOfView;
            _camera.Weight = frame.Weight;
            _camera.KeepsLook = frame.KeepsLook;
            _camera.LookYaw = 0f;
            _camera.LookPitch = frame.LookPitch;
            _camera.IsActive = true;
            // The blocked controls freeze the body's facing where the player looked before.
            if (frame.KeepsLook == false && _characterMovable.LocalMovable != null)
                _characterMovable.LocalMovable.SetOwnerLook(frame.BodyYaw, frame.LookPitch);
        }

        // Nothing for a cutscene that is not on.
        public void End(object cutscene) {
            if (_cutscene == null || _cutscene != cutscene)
                return;

            _cutscene = null;
            _camera.IsActive = false;
            _controlBlock.Release(this);
            _hudVisibility.SetHidden(this, false);
            _musicMute.Release(this);
        }
    }
}
