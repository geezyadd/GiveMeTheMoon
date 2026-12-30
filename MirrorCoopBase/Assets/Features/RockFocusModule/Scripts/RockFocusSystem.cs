using Features.CameraModule.Scripts.Services;
using UnityEngine;
using Zenject;

namespace Features.RockFocusModule {
    // While the local player drills the rock it stands on the view focuses on that rock: the blur behind it comes, and
    // goes away smoothly after the drilling. For this peer only.
    public sealed class RockFocusSystem : ILateTickable {
        private readonly RockFocusModel _model;
        private readonly RockFocusConfiguration _configuration;
        private readonly RockFocusVolume _volume;
        private readonly FocusedRock _rock;
        private readonly DrillingWatch _drilling;
        private readonly IGameCameraService _gameCameraService;

        private float _focus;
        private float _start;

        public RockFocusSystem(RockFocusModel model, RockFocusConfiguration configuration, RockFocusVolume volume,
                               FocusedRock rock, DrillingWatch drilling, IGameCameraService gameCameraService) {
            _model = model;
            _configuration = configuration;
            _volume = volume;
            _rock = rock;
            _drilling = drilling;
            _gameCameraService = gameCameraService;
        }

        public void LateTick() {
            Camera camera = _gameCameraService.OutputCamera;
            bool isOnRock = _model.IsOn && camera != null && _rock.TryUpdate();
            bool isFocused = isOnRock && _drilling.IsDrilling;
            if (isFocused == false && _focus <= 0f)
                return;

            float seconds = isFocused ? _configuration.FocusSeconds : _configuration.ReleaseSeconds;
            _focus = Mathf.MoveTowards(_focus, isFocused ? 1f : 0f, Time.deltaTime / seconds);
            // A rock let go of (or broken) keeps the last depth while the blur goes away.
            if (isOnRock)
                _start = ReadStart(camera.transform);

            if (_focus <= 0f)
                _volume.Hide();
            else
                _volume.Show(_start, RockFocusDistance.End(_start, _configuration.BlurRange, _focus));
        }

        private float ReadStart(Transform view) =>
            RockFocusDistance.Start(new Ray(view.position, view.forward), _rock.Centre, _rock.Radius,
                _configuration.SharpBehind, _configuration.NearestStart);
    }
}
